using App.Models;
using App.Repositories;
using Form = App.Models.Form;

namespace App.Services;

public class AppService
{
    public static void Validate(Form formData)
    {
        if (string.IsNullOrWhiteSpace(formData.FullName))
            throw new ArgumentException("Введите ФИО.");
        if (!Enum.IsDefined(formData.Contract.Type))
            throw new ArgumentException("Укажите статус договора.");
        if (!formData.Patent.HasPatent) return;

        var date = formData.Patent.IssueDate?.Date;
        var today = DateTime.Today;
        if (date == null)
            throw new ArgumentException("Укажите дату выдачи патента.");
        if (date > today || date < today.AddMonths(-2))
            throw new ArgumentException("Дата патента не должна быть в будущем или старше двух месяцев.");
    }

    public RoadMap CreateRoadmap(Form formData)
    {
        var roadmap = new RoadMap { Form = formData };
        roadmap.Steps = CreateSteps(formData);
        return roadmap;
    }

    private List<Step> CreateSteps(Form formData)
    {
        var repository = new StepRepository();
        var steps = new List<Step>();
        foreach (var rule in repository.GetRules())
        {
            if (!repository.Filter(rule, formData)) continue;
            var deadline = repository.DateCalc(rule, formData);
            steps.Add(new Step(rule.Description, deadline));
        }

        return [.. steps.OrderBy(step => step.Deadline)];
    }
}
