using Form = App.Models.Form;

using App.Models;

namespace App.Repositories;

public record StepRule(
    Func<DateTime, DateTime>? Offset,
    string Description,
    Func<Form, bool> Filter
);

public class StepRepository
{
    private static readonly StepRule[] Rules =
    [
        new(
            date => date.AddMonths(2),
            "Трудоустройство: заключите трудовой договор или договор ГПХ в течение 2 месяцев с даты выдачи патента.",
            form => form.Patent.HasPatent && !form.Contract.HasContract
        ),
        new(
            date => date.AddMonths(2),
            "Уведомление МВД об осуществлении трудовой деятельности: после заключения договора направьте уведомление с копией договора в территориальный орган МВД через Госуслуги или по почте, не позднее 2 месяцев с даты выдачи патента.",
            form => form.Patent.HasPatent && form.Contract.HasContract
        )
    ];

    public IReadOnlyList<StepRule> GetRules() => Rules;

    public bool Filter(StepRule rule, Form formData) => rule.Filter(formData);

    public DateTime? DateCalc(StepRule rule, Form formData)
    {
        if (rule.Offset is null)
            return null;

        var issueDate = formData.Patent.IssueDate!.Value.Date;
        return rule.Offset(issueDate);
    }
}
