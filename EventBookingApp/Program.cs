using System;
using System.Collections.Generic;

namespace EventBookingSystem
{
    class Program
    {
        static List<Attendee> attendees = new List<Attendee>();
        static List<Event> events = new List<Event>();

        static int nextAttendeeId = 1;
        static int nextEventId = 1;

        static void Main(string[] args)
        {
            RunMenu();
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Add Attendee");
                Console.WriteLine("2. Add Event");
                Console.WriteLine("3. View Attendees");
                Console.WriteLine("4. View Events");
                Console.WriteLine("5. Book Event");
                Console.WriteLine("6. Cancel Booking");
                Console.WriteLine("7. Show Attendee Events");
                Console.WriteLine("8. Show Event Attendees");
                Console.WriteLine("9. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddAttendee(); break;
                    case "2": AddEvent(); break;
                    case "3": ShowAttendees(); break;
                    case "4": ShowEvents(); break;
                    case "5": BookEvent(); break;
                    case "6": CancelBooking(); break;
                    case "7": ShowAttendeeEvents(); break;
                    case "8": ShowEventAttendees(); break;
                    case "9": return;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static void AddAttendee()
        {
            Console.Write("Enter attendee name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Create Attendee object:");

            Attendee attendee = new Attendee
            {
                Id = nextAttendeeId,
                Name = name
            };
            attendees.Add(attendee);
            nextAttendeeId++;
        }

        static void AddEvent()
        {
            Console.Write("Enter event title: ");
            string title = Console.ReadLine();

            Console.Write("Enter event capacity: ");
            if (!int.TryParse(Console.ReadLine(), out int capacity))
            {
                Console.WriteLine("Invalid capacity.");
                return;
            }

            Event newEvent = new Event
            {
                Id = nextEventId,
                Title = title,
                Capacity = capacity
            };
            events.Add(newEvent);
            nextEventId++;
        }

        static void ShowAttendees()
        {
            attendees.FindAll(a => true).ForEach(a =>
            {
                Console.WriteLine($"ID: {a.Id}, Name: {a.Name}");
            });
        }

        static void ShowEvents()
        {
            events.FindAll(e => true).ForEach(e =>
            {
                Console.WriteLine($"ID: {e.Id}, Title: {e.Title}, Capacity: {e.Capacity}, Booked: {e.AttendeeIds.Count}");
            });
        }

        static void BookEvent()
        {
            Console.Write("Attendee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int attendeeId))
            {
                Console.WriteLine("Invalid attendee ID.");
                return;
            }

            Console.Write("Event ID: ");
            if (!int.TryParse(Console.ReadLine(), out int eventId))
            {
                Console.WriteLine("Invalid event ID.");
                return;
            }

            attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.Add(eventId);
            events.Find(e => e.Id == eventId)?.AttendeeIds.Add(attendeeId);
            if (events.Find(e => e.Id == eventId)?.AttendeeIds.Count > events.Find(e => e.Id == eventId)?.Capacity)
            {
                Console.WriteLine("Event is fully booked.");
                attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.Remove(eventId);
                events.Find(e => e.Id == eventId)?.AttendeeIds.Remove(attendeeId);
            }
            if (attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.Count > 5)
            {
                Console.WriteLine("Attendee cannot book more than 5 events.");
                attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.Remove(eventId);
                events.Find(e => e.Id == eventId)?.AttendeeIds.Remove(attendeeId);
            }
        }

        static void CancelBooking()
        {
            Console.Write("Attendee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int attendeeId))
            {
                Console.WriteLine("Invalid attendee ID.");
                return;
            }

            Console.Write("Event ID: ");
            if (!int.TryParse(Console.ReadLine(), out int eventId))
            {
                Console.WriteLine("Invalid event ID.");
                return;
            }

            attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.Remove(eventId);
            events.Find(e => e.Id == eventId)?.AttendeeIds.Remove(attendeeId);
        }

        static void ShowAttendeeEvents()
        {
            Console.Write("Attendee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int attendeeId))
            {
                Console.WriteLine("Invalid attendee ID.");
                return;
            }

            attendees.Find(a => a.Id == attendeeId)?.BookedEventIds.ForEach(eventId =>
            {
                Event e = events.Find(ev => ev.Id == eventId);
                if (e != null)
                {
                    Console.WriteLine($"ID: {e.Id}, Title: {e.Title}");
                }
            });
        }

        static void ShowEventAttendees()
        {
            Console.Write("Event ID: ");
            if (!int.TryParse(Console.ReadLine(), out int eventId))
            {
                Console.WriteLine("Invalid event ID.");
                return;
            }

            events.Find(e => e.Id == eventId)?.AttendeeIds.ForEach(attendeeId =>
            {
                Attendee a = attendees.Find(at => at.Id == attendeeId);
                if (a != null)
                {
                    Console.WriteLine($"ID: {a.Id}, Name: {a.Name}");
                }
            });
        }
    }

    class Attendee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<int> BookedEventIds { get; set; } = new List<int>();
    }

    class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Capacity { get; set; }

        public List<int> AttendeeIds { get; set; } = new List<int>();
    }
}