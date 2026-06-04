#region PART 01 
/*
 * - Question 01:
 * 
 * a) Composition
 * b) Association
 * c) Inheritance
 * d) Aggregation
 * e) Dependency
 * 
 * -Question 02:
 * a) Yes, it can be accessed through a child in another assembly, but no it cannot be accessed through an object instance from outside.
 * b) protected internal: can be accessed in the same assembly (like internal) and also derived classes in other assemblies
 *    private protected: can be accessed in the containing class ( like private) and the derived classes in the same assembly
 *    
 * c) sealed in a class prevents inheritance, in a method it prevents overriding in inheriting classes.
 * d) yes, sealed only prevents inheritance.
  
 */
#endregion

#region PART 02

using ClassLibrary1;

Cinema cinema1 = new Cinema("Cinema1");

cinema1.OpenCinema();

var ticket1 = new StandardTicket("Inception", 120, "A-1");
var ticket2 = new VIPTicket("Yu-Gi-Oh", 150, true);
var ticket3 = new IMAXTicket("Avatar", 210, true);

cinema1.AddTicket(ticket1);
cinema1.AddTicket(ticket2);
cinema1.AddTicket(ticket3);

cinema1.PrintAllTickets();

cinema1.CloseCinema();

Console.WriteLine($"Total tickets sold: {Ticket.GetTotalTickets()}");

#endregion 
