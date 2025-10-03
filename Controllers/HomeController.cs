using Events_asp_eng.Database;
using Events_asp_eng.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace Events_asp_eng.Controllers
{
    public class HomeController : Controller
    {
        public static int current_user_id {  get; set; }

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public IActionResult Index() => View();
        
        [HttpPost]
        public IActionResult Index(string name_ , DateTime date) {
           

            using (var db = new AppDBContext())
            {
                DateTime date_to_add = date.Date;
                DateTime time_to_add = date;

                //User current db
                User current_user_db = db.users.Where(x => x.UserId == current_user_id).FirstOrDefault();
                db.SaveChanges();

                //Check if this date already exists in database
                bool isDateAlreadyInDb = db.event_dates.Select(x => x.DateTime_).Contains(date_to_add);


                //Actions if date exists in database
                if (isDateAlreadyInDb)
                {
                    EventDate eventDateToAdd = db.event_dates.Where(x => x.DateTime_ == date_to_add).FirstOrDefault();
                    int idDateToAlter = db.event_dates.Where(x => x.DateTime_ == date_to_add).Select(x => x.EventDateId).FirstOrDefault();
                    db.event_times.Add(new EventTime() { Name = name_, EventDate = eventDateToAdd, DateTime_ = date });


                    db.SaveChanges();


                }

                //Actions if date doesn't exist in database
                else
                {
                  

                    db.event_dates.Add(new EventDate() { DateTime_ = date_to_add, User = current_user_db });
                     db.SaveChanges();
                    EventDate eventDateToAlter = db.event_dates.Where(x => x.DateTime_ == date_to_add).FirstOrDefault();
                    db.event_times.Add(new EventTime() { Name = name_, EventDate = eventDateToAlter, DateTime_ = date });


                    db.SaveChanges();
                }



            }
            return RedirectToAction("Index", "Home");

        }//$"Title: {name_}. Date: {date}";

        //Display all events
        [HttpGet]
        public IActionResult AllEvents() {
            EventViewModel eventViewModel = new EventViewModel();
            using (AppDBContext db = new AppDBContext())
            {
               

                //Получение списка из Событий из базы данных для общего вывода
                eventViewModel.eventDates = db.event_dates.Where(x => x.UserId == current_user_id).OrderBy(x => x.DateTime_).ToList();
                eventViewModel.eventTimes = db.event_times.Where(x => x.EventDate.UserId == current_user_id).OrderBy(x => x.DateTime_).ToList();

                db.SaveChanges();
            }

            return View(eventViewModel); 
        }
        //Delete unnecessary or completed events
        [HttpPost]
        public IActionResult AllEvents(List<string> deleting_string_list)
        {
            EventViewModel eventViewModel = new EventViewModel();
            using (AppDBContext db = new AppDBContext())
            {
                //Get lists of strings that were selected for deletion and event date IDs

                List<string> deleting_string_list_string = new List<string>();
                List<int> deleting_string_list_int = new List<int>();
                List<string> deleting_string_list_date = new List<string>();

                //Parse received strings and split them by name, date ID and date
                for (int aa = 0; aa< deleting_string_list.Count; aa++)
                {

                    string[] strings = deleting_string_list[aa].Split("___;___");
                    deleting_string_list_string.Add(strings[0]);
                    deleting_string_list_int.Add(Convert.ToInt32(strings[1]));
                    deleting_string_list_date.Add(strings[2]);

                }


                List<EventTime> events_to_delete = new List<EventTime>();
                
                
                List<EventTime> all_events = db.event_times.Where(x => x.EventDate.UserId == current_user_id).ToList();
                foreach (var eventt in all_events)
                {
                    for(int bb = 0;bb< deleting_string_list_string.Count; bb++)
                    {
                        if(eventt.EventDateId == deleting_string_list_int[bb] && eventt.Name == deleting_string_list_string[bb] && eventt.DateTime_.ToString() == deleting_string_list_date[bb])
                        {
                            events_to_delete.Add(eventt);
                        }
                    }

                }

                var idEmptyDateToDelete = events_to_delete.Select(x => x.EventDateId).ToList();
                //Delete events
                db.event_times.RemoveRange(events_to_delete);
                db.SaveChanges();

                //Check and delete dates without events
                List<EventDate> all_events_date = db.event_dates.ToList();
                var empty_dates = new List<EventDate>();
                foreach(var eventt in all_events_date)
                {
                    if(eventt.eventTimes == null)
                    {
                        empty_dates.Add(eventt);
                    }

                }

         
                db.event_dates.RemoveRange(empty_dates);
                db.SaveChanges();

                //Get event list of user, for transfering into method 
                eventViewModel.eventDates = db.event_dates.Where(x => x.UserId == current_user_id).OrderBy(x => x.DateTime_).ToList();
                eventViewModel.eventTimes = db.event_times.Where(x => x.EventDate.UserId == current_user_id).OrderBy(x => x.DateTime_).ToList();

            }
            return View(eventViewModel);

        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
