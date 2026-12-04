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
            null,
            "Получить патент (заглушка).",
            form => !form.Patent.HasPatent
        ),
        new(
            date => date.AddDays(7),
            "Проверить данные полученного патента (заглушка).",
            form => form.Patent.HasPatent
        ),
        new(
            date => date.AddMonths(2),
            "Заключить трудовой договор или договор ГПХ (заглушка).",
            form => form.Patent.HasPatent && !form.Contract.HasContract
        ),
        new(
            date => date.AddMonths(2),
            "Подготовить сведения о трудовом договоре (заглушка).",
            form => form.Patent.HasPatent && form.Contract.Type == ContractType.Employment
        ),
        new(
            date => date.AddMonths(2),
            "Подготовить сведения о договоре ГПХ (заглушка).",
            form => form.Patent.HasPatent && form.Contract.Type == ContractType.CivilLaw
        ),
        new(
            date => date.AddMonths(1),
            "Проверить следующий платёж по патенту (заглушка).",
            form => form.Patent.HasPatent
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
