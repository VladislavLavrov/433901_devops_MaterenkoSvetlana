using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrmMetal.Models;

[Table("Users")]
public class Employee
{
    [Key]
    public int UserID { get; set; }

    [Required(ErrorMessage = "Укажите ФИО")]
    [MaxLength(200)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Укажите логин")]
    [MaxLength(100)]
    public string Login { get; set; } = "";

    [MaxLength(128)]
    public string Password { get; set; } = "";

    [MaxLength(100)]
    public string Position { get; set; } = "";

    [MaxLength(50)]
    public string Role { get; set; } = "";

    public ICollection<Request> Requests { get; set; } = new List<Request>();
    public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
}

[Table("Clients")]
public class Client
{
    [Key]
    public int ClientID { get; set; }

    [Required(ErrorMessage = "Укажите наименование организации")]
    [MaxLength(300)]
    public string CompanyName { get; set; } = "";

    [MaxLength(12)]
    public string INN { get; set; } = "";

    [MaxLength(200)]
    public string ContactPerson { get; set; } = "";

    [MaxLength(50)]
    public string Phone { get; set; } = "";

    [MaxLength(200)]
    public string Email { get; set; } = "";

    [MaxLength(400)]
    public string Address { get; set; } = "";

    public string Comment { get; set; } = "";

    public ICollection<Request> Requests { get; set; } = new List<Request>();
}

[Table("Requests")]
public class Request
{
    [Key]
    public int RequestID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите клиента")]
    public int ClientID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите ответственного")]
    public int UserID { get; set; }

    [DataType(DataType.Date)]
    public DateTime RequestDate { get; set; } = DateTime.Today;

    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Выберите статус")]
    [MaxLength(50)]
    public string Status { get; set; } = "";

    public Client? Client { get; set; }
    public Employee? User { get; set; }
    public ICollection<CustomerOrder> Orders { get; set; } = new List<CustomerOrder>();
}

[Table("Orders")]
public class CustomerOrder
{
    [Key]
    public int OrderID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите заявку")]
    public int RequestID { get; set; }

    [Required(ErrorMessage = "Укажите номер заказа")]
    [MaxLength(50)]
    public string OrderNumber { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime PlannedDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Выберите статус")]
    [MaxLength(50)]
    public string Status { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }

    public Request? Request { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderServiceLine> ServiceLines { get; set; } = new List<OrderServiceLine>();
    public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
}

[Table("Products")]
public class Product
{
    [Key]
    public int ProductID { get; set; }

    [Required(ErrorMessage = "Укажите наименование")]
    [MaxLength(300)]
    public string ProductName { get; set; } = "";

    [MaxLength(100)]
    public string Category { get; set; } = "";

    [MaxLength(50)]
    public string SteelGrade { get; set; } = "";

    [MaxLength(100)]
    public string Size { get; set; } = "";

    [MaxLength(20)]
    public string Unit { get; set; } = "";

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

[Table("Services")]
public class ServiceItem
{
    [Key]
    public int ServiceID { get; set; }

    [Required(ErrorMessage = "Укажите наименование услуги")]
    [MaxLength(300)]
    public string ServiceName { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 100000000)]
    public decimal Price { get; set; }

    public ICollection<OrderServiceLine> OrderServices { get; set; } = new List<OrderServiceLine>();
}

[Table("OrderItems")]
public class OrderItem
{
    [Key]
    public int OrderItemID { get; set; }

    public int OrderID { get; set; }
    public int ProductID { get; set; }

    [Column(TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public CustomerOrder? Order { get; set; }
    public Product? Product { get; set; }
}

[Table("OrderServices")]
public class OrderServiceLine
{
    [Key]
    public int OrderServiceID { get; set; }

    public int OrderID { get; set; }
    public int ServiceID { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public CustomerOrder? Order { get; set; }
    public ServiceItem? Service { get; set; }
}

[Table("TaskStatuses")]
public class TaskStatusRecord
{
    [Key]
    public int StatusID { get; set; }

    [MaxLength(50)]
    public string StatusName { get; set; } = "";

    public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
}

[Table("Tasks")]
public class WorkTask
{
    [Key]
    public int TaskID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите исполнителя")]
    public int UserID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите заказ")]
    public int OrderID { get; set; }

    [Required(ErrorMessage = "Укажите название задачи")]
    [MaxLength(300)]
    public string TaskName { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime Deadline { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите статус")]
    public int StatusID { get; set; }

    public Employee? User { get; set; }
    public CustomerOrder? Order { get; set; }
    public TaskStatusRecord? Status { get; set; }
}
