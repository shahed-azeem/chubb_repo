using System;
using System.Collections.Generic;

public class Ticket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }

    public Ticket(int ticketId, string description, string status)
    {
        TicketId = ticketId;
        Description = description;
        Status = status;
    }
}

public class TechnicalSupportExercise
{
    public Queue<Ticket> PendingTickets = new Queue<Ticket>();
    public Stack<Ticket> ResolvedTickets = new Stack<Ticket>();

    public void AddTicket(Ticket ticket)
    {
        if (ticket.TicketId <= 0 || ticket.Description == "")
        {
            Console.WriteLine("Ticket details are invalid; ticket was not added.");
            return;
        }

        foreach (Ticket pendingTicket in PendingTickets)
        {
            if (pendingTicket.TicketId == ticket.TicketId)
            {
                Console.WriteLine("Ticket ID " + ticket.TicketId + " already exists.");
                return;
            }
        }

        foreach (Ticket resolvedTicket in ResolvedTickets)
        {
            if (resolvedTicket.TicketId == ticket.TicketId)
            {
                Console.WriteLine("Ticket ID " + ticket.TicketId + " already exists.");
                return;
            }
        }

        ticket.Status = "Pending";
        PendingTickets.Enqueue(ticket);
        Console.WriteLine("Added ticket " + ticket.TicketId + ": " + ticket.Description + ".");
    }

    public void ProcessNextTicket()
    {
        if (PendingTickets.Count == 0)
        {
            Console.WriteLine("There are no pending tickets to process.");
            return;
        }

        Ticket ticket = PendingTickets.Dequeue();
        ticket.Status = "Resolved";
        ResolvedTickets.Push(ticket);
        Console.WriteLine("Processed ticket " + ticket.TicketId + " (" + ticket.Description +
            "); status: " + ticket.Status + ".");
    }

    public void DisplayPendingTickets()
    {
        if (PendingTickets.Count == 0)
        {
            Console.WriteLine("There are no pending tickets.");
            return;
        }

        foreach (Ticket ticket in PendingTickets)
        {
            DisplayTicket(ticket);
        }
    }

    public void DisplayMostRecentlyResolvedTicket()
    {
        if (ResolvedTickets.Count == 0)
        {
            Console.WriteLine("There are no resolved tickets.");
            return;
        }

        DisplayTicket(ResolvedTickets.Peek());
    }

    public void ReopenMostRecentlyResolvedTicket()
    {
        if (ResolvedTickets.Count == 0)
        {
            Console.WriteLine("There are no resolved tickets to reopen.");
            return;
        }

        Ticket ticket = ResolvedTickets.Pop();
        ticket.Status = "Pending";
        PendingTickets.Enqueue(ticket);
        Console.WriteLine("Reopened ticket " + ticket.TicketId +
            "; it was added to the end of the pending queue.");
    }

    public void DisplayTicketCounts()
    {
        Console.WriteLine("Pending: " + PendingTickets.Count);
        Console.WriteLine("Resolved: " + ResolvedTickets.Count);
    }

    private void DisplayTicket(Ticket ticket)
    {
        Console.WriteLine("ID: " + ticket.TicketId + ", Description: " + ticket.Description +
            ", Status: " + ticket.Status);
    }
}
