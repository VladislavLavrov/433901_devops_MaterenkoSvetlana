namespace CrmMetal.Data;

/// <summary>
/// Списки статусов заявок и заказов. В отчёте по практике эти статусы
/// выбираются из справочника, но отдельные таблицы для них не описаны:
/// поля Requests.Status и Orders.Status имеют тип VARCHAR.
/// Наименования в отчёте не приведены и заданы здесь как техническое решение.
/// </summary>
public static class Catalogs
{
    public static readonly string[] RequestStatuses = ["Новая", "В обработке", "Выполнена", "Отклонена"];
    public static readonly string[] OrderStatuses = ["Оформлен", "В работе", "Выполнен", "Отменен"];
}
