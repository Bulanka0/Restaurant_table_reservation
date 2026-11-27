using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Table;

public record class TableModel(
    int Id,
    int Number,
    int Seats,
    bool IsAvailable,
    TimeSpan BookableFrom,
    TimeSpan BookableTo) : IModel<int>;
