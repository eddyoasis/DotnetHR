using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HRAdmin.BackgroundServices;
using HRAdmin.Constants;
using HRAdmin.Enums;
using HRAdmin.Helper;
using HRAdmin.Helper.Mapper;
using HRAdmin.Models.AuditLogs;
using HRAdmin.Models.MarginCalls;
using HRAdmin.Services;
using HRAdmin.ViewModels;
using Newtonsoft.Json;

namespace HRAdmin.Controllers
{
    public class MarginCallMTMController(
        IApiService _apiService,
        IBackgroundTaskQueue taskQueue,
        IMarginCallService _marginCallService,
        IEmailNotificationService _emailNotificationService,
        IEmailService _emailService,
        IEmailGroupService _emailGroupService,
        IAuditLogService _auditLogService,
        IMapModel _mapper
        ) : ControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var currencySearchEnum = ConverterHelper.ToSelectList<CurrencySearchEnum>();
            var marginCallSearchStatusEnum = ConverterHelper.ToSelectList<MarginCallSearchStatusEnum>();
            var yesNoEnum = ConverterHelper.ToSelectList<YesNoEnum>();

            var collateralCcy = ConverterHelper.ToSelectList(await _marginCallService.GetAllCollateralCcyMTM());
            var imCcy = ConverterHelper.ToSelectList(await _marginCallService.GetAllIMCcyMTM());
            var vmCcy = ConverterHelper.ToSelectList(await _marginCallService.GetAllVMCcyMTM());

            var marginCallOrderByColumns = ConverterHelper.ToSelectList<MarginCallOrderByColumn>();

            return View(new MarginCallSearchReq
            {
                PageNumber = 1,
                PageSize = AppConstants.DefaultPageSize,
                Collateral_Ccy = collateralCcy,
                IM_Ccy = imCcy,
                VM_Ccy = vmCcy,
                EODTriggerFlag = yesNoEnum,
                MarginCallFlag = yesNoEnum,
                MTMTriggerFlag = yesNoEnum,
                SelectedMarginCallFlag = 2,
                MarginCallOrderByColumns = marginCallOrderByColumns
            });
        }

        [HttpPost]
        public async Task<IActionResult> SearchMarginCalls([FromBody] MarginCallSearchReq req)
        {
            var paginatedResult = _marginCallService.GetMarginCallMTMAll(req);

            //ViewData["isMaginModeAll"] = req.Selected_MarginMode == (int)MarginCallMode.All ? 1 : 0;
            ViewData["isMaginModeAll"] = 1;

            return PartialView("_Search", paginatedResult);
        }

        [HttpPost]
        public async Task<IActionResult> TestWorkflow()
        {
            var url = "https://765ea82fef99e6ba89c418fc4e5a22.9c.environment.api.powerplatform.com:443/powerautomate/automations/direct/workflows/4d8296d79f7f42869e4083de83b7acda/triggers/manual/paths/invoke/?api-version=1";
            var req = new { Email = "eddy.wang@kgi.com" };

            var ssss = await _apiService.CallApiAsync<object>(url, HttpMethod.Post, req);

            return Json(new { success = true });
        }

        [Authorize]
        public async Task<IActionResult> ResetFlag(string id)
        {
            if (id.IsNotNullOrEmpty())
            {
                try
                {
                    var entity = _marginCallService.GetMarginCallMTM(id);
                    if (entity == null)
                    {
                        return NotFound();
                    }

                    var isSuccess = await _marginCallService.ResetFlagMTM(id);
                    if (isSuccess)
                    {
                        var auditReq = new AuditLog
                        {
                            TypeID = (int)AuditLogTypeEnum.AutoMarginMTM,
                            ActionID = (int)AuditLogActionEnum.ResetFlag,
                            Name = entity.PortfolioID,
                            CreatedBy = Username,
                            CreatedAt = DateTime.Now,
                            NewValue = JsonConvert.SerializeObject(entity)
                        };

                        await _auditLogService.AddAsync(auditReq);

                        return Json(new { success = true });
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error Reset flag: " + ex.Message);
                }
            }

            return Json(new { success = false });
        }


        [Authorize]
        public async Task<IActionResult> Details(string id)
        {
            var entity = _marginCallService.GetMarginCallMTM(id);
            if (entity == null)
            {
                return NotFound();
            }

            return PartialView("_DetailPartial", entity);
        }

        [Authorize]
        public async Task<IActionResult> StoplossIMDetail(string id)
        {
            var result = _marginCallService.GetMTMIMProduct(id);
            if (result == null)
            {
                return NotFound();
            }

            return PartialView("_StoplossIMDetailPartial", result);
        }

        [Authorize]
        public async Task<IActionResult> ApproveStoploss(string id)
        {
            var entity = _marginCallService.GetMarginCallMTM(id);
            if (entity == null)
            {
                return NotFound();
            }

            var emailGroups = await _emailGroupService.GetAllAsync();
            if (emailGroups.Any())
            {
                entity.EmailGroupSelections = 
                    emailGroups
                    .Where(x=>x.TypeID == (int)EmailGroupTypeEnum.StopLoss)
                    .ToList();
            }

            var emailNotifications = await _emailNotificationService.GetAllAsync();
            if (emailNotifications.Any())
            {
                entity.EmailTemplateList =
                        emailNotifications
                        .Where(x => x.TypeID == (int)EmailNotificationTypeEnum.MTMStoploss)
                        .Select(x => new SelectListItem
                        {
                            Text = x.MarginType,
                            Value = x.EmailTemplate
                        })
                        .ToList();
            }


            var stoplossOrderDetail = _marginCallService.GetMTMStoplossOrderDetail(id);
            entity.StoplossOrderDetail = stoplossOrderDetail?.Action;

            return PartialView("_ApproveStoplossPartial", entity);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveStoploss(MarginCallViewModel model)
        {
            if (model.PortfolioID.IsNotNullOrEmpty())
            {
                try
                {
                    var entity = _marginCallService.GetMarginCallMTM(model.PortfolioID);
                    if (entity == null)
                    {
                        return NotFound();
                    }

                    _mapper.Map(entity, model);

                    var isSuccess = await _marginCallService.ApproveMarginCallMTMStoploss(model);
                    if (isSuccess)
                    {
                        var auditReq = new AuditLog
                        {
                            TypeID = (int)AuditLogTypeEnum.AutoMarginMTM,
                            ActionID = (int)AuditLogActionEnum.ApproveStoploss,
                            Name = model.PortfolioID,
                            CreatedBy = Username,
                            CreatedAt = DateTime.Now,
                            NewValue = JsonConvert.SerializeObject(model)
                        };

                        await _auditLogService.AddAsync(auditReq);

                        return Json(new { success = true });
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error approving record: " + ex.Message);
                }
            }

            var emailGroups = await _emailGroupService.GetAllAsync();
            if (emailGroups.Any())
            {
                model.EmailGroupSelections =
                    emailGroups
                    .Where(x => x.TypeID == (int)EmailGroupTypeEnum.StopLoss)
                    .ToList();
            }

            var emailNotifications = await _emailNotificationService.GetAllAsync();
            if (emailNotifications.Any())
            {
                model.EmailTemplateList =
                        emailNotifications
                        .Where(x => x.TypeID == (int)EmailNotificationTypeEnum.MTMStoploss)
                        .Select(x => new SelectListItem
                        {
                            Text = x.MarginType,
                            Value = x.EmailTemplate
                        })
                        .ToList();
            }

            return PartialView("_ApproveStoplossPartial", model);
        }

        [Authorize]
        public async Task<IActionResult> Approve(string id)
        {
            var entity = _marginCallService.GetMarginCallMTM(id);
            if (entity == null)
            {
                return NotFound();
            }

            entity.EmailTo = _marginCallService.GetClientEmail(id).Email;

            var emailGroups = await _emailGroupService.GetAllAsync();
            if (emailGroups.Any())
            {
                entity.EmailGroupSelections =
                    emailGroups
                    .Where(x => x.TypeID == (int)EmailGroupTypeEnum.AutoMargin)
                    .ToList();
            }

            var emailNotifications = await _emailNotificationService.GetAllAsync();
            if (emailNotifications.Any())
            {
                entity.EmailTemplateList =
                        emailNotifications
                        .Where(x => x.TypeID == (int)EmailNotificationTypeEnum.MTM)
                        .Select(x => new SelectListItem
                        {
                            Text = x.MarginType,
                            Value = x.EmailTemplate
                        })
                        .ToList();
            }

            return PartialView("_ApprovePartial", entity);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(MarginCallViewModel model)
        {
            if (model.PortfolioID.IsNotNullOrEmpty())
            {
                try
                {
                    var entity = _marginCallService.GetMarginCallMTM(model.PortfolioID);
                    if (entity == null)
                    {
                        return NotFound();
                    }

                    _mapper.Map(entity, model);

                    var isSuccess = await _marginCallService.ApproveMarginCallMTM(model);
                    if (isSuccess)
                    {
                        var auditReq = new AuditLog
                        {
                            TypeID = (int)AuditLogTypeEnum.AutoMarginMTM,
                            ActionID = (int)AuditLogActionEnum.Approve,
                            Name = model.PortfolioID,
                            CreatedBy = Username,
                            CreatedAt = DateTime.Now,
                            NewValue = JsonConvert.SerializeObject(model)
                        };

                        await _auditLogService.AddAsync(auditReq);

                        return Json(new { success = true });
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error approving record: " + ex.Message);
                }
            }

            var emailGroups = await _emailGroupService.GetAllAsync();
            if (emailGroups.Any())
            {
                model.EmailGroupSelections =
                    emailGroups
                    .Where(x => x.TypeID == (int)EmailGroupTypeEnum.AutoMargin)
                    .ToList();
            }

            var emailNotifications = await _emailNotificationService.GetAllAsync();
            if (emailNotifications.Any())
            {
                model.EmailTemplateList =
                        emailNotifications
                        .Where(x => x.TypeID == (int)EmailNotificationTypeEnum.MTM)
                        .Select(x => new SelectListItem
                        {
                            Text = x.MarginType,
                            Value = x.EmailTemplate
                        })
                        .ToList();
            }

            return PartialView("_ApprovePartial", model);
        }
    }
}
