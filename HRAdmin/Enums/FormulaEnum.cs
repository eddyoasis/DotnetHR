using System.ComponentModel.DataAnnotations;

namespace HRAdmin.Enums
{
    public enum FormulaTypeEnum
    {
        [Display(Name = "Auto Margin")]
        AutoMargin = 1,

        [Display(Name = "Stop Loss")]
        StopLoss = 2
    }

    public enum FormulaTypeSearchEnum
    {
        [Display(Name = "All")]
        All = 0,

        [Display(Name = "Auto Margin")]
        AutoMargin = 1,

        [Display(Name = "Stop Loss")]
        StopLoss = 2
    }
}
