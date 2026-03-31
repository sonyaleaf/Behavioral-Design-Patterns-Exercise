/* 
 * OrderMediator, OrderService, PaymentService, InventoryService, and NotificationService use the Mediator
 * pattern. The mediator was updated to take an Order, so that it could adapt to changes in the orders state controlled
 * by the state pattern. The state can be either changed through the Context or through the Update method. If
 * updated through the NotificationService. If updated through the NotificationService, the customer is also notified.
 * In this way the Observer pattern works together with the Mediator pattern. NotificationService and IOrderStatusNotifier
 * are the files where the Observer pattern is applied.
 * 
 * The State pattern is implemented with CanceledState, ProcessingState, PendingState, ShippedState, and IOrderState.
 * The code below shows how this pattern can be used with OrderContext to change the state of the Order.
 * 
 * The Iterator pattern is implemented with OrderArray, OrderCollection, and OrderIterator. As shown below,
 * the Iterator pattern can be used with the Repository pattern to store each Order in the OrderArray in the
 * InMemoryOrderRepository.
 * 
 * The Visitor pattern is used with the classes OrderCount, OrderRevenue, and ReportVisitor and interfaces
 * IOrderComponent and IOrderVisitor to report on the total number of orders and revenue from the orders.
 * 
 * The Repository pattern is implemented with IOrderRepository, DatabaseOrderRepository, and InMemoryOrderRepository.
 * InMemoryOrderRepository is used below to create a temporary repository of Orders created. A DatabaseOrderRepository
 * would use another class to store the data permanently in a database.
 */

// See https://aka.ms/new-console-template for more information
using Module8;

int id = 1;
var repo = new InMemoryOrderRepository();

var order = new Order() { Id = id++ };
repo.Add(order);

var mediator = new OrderMediator(order);
var orderService = new OrderService(mediator);
var paymentService = new PaymentService(mediator);
var inventoryService = new InventoryService(mediator);
var notificationService = new NotificationService(mediator);
mediator.OrderService = orderService;
mediator.PaymentService = paymentService;
mediator.InventoryService = inventoryService;
mediator.NotificationService = notificationService;

notificationService.Attach(order);

orderService.PlaceOrder();

order.Context.Shipped();
order.Context.Processing();
order.Context.Shipped();
order.Context.Canceled();

orderService.PlaceOrder();

var orders = new OrderArray();
orders.AddOrder(new Order() { Id = id++ });
orders.AddOrder(new Order() { Id = id++ });
orders.AddOrder(new Order() { Id = id++ });

var iterator = orders.CreateIterator();
while(iterator.HasNext())
{
    var item = iterator.Next();
    repo.Add(item);
}

foreach(var item in repo.GetAll())
{
    Console.WriteLine($"Order {item.Id} state: {item.Context.GetState().GetType().Name}");
}

var components = new IOrderComponent[] { new OrderRevenue(), new OrderCount() };
var report = new ReportVisitor();
foreach (var c in components) c.Accept(report);