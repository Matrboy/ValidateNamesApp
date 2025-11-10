using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace ValidateNames_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private static List<User> _users = new List<User>()
        {
            new User() { FullName = "Смир@нова Анна Витальевна" },
            new User() { FullName = "Орлов Игорь Александрович" },
            new User() { FullName = "Кузнецова Марина Геннадиевна" },
            new User() { FullName = "Василь*ев Юрий Петрович" },
            new User() { FullName = "Ива3нова Ели1завета Констант!иновна" },
            new User() { FullName = "Федоров Михаил Борисович" },
            new User() { FullName = "Сидорова Виктория Вячеславовна" },
            new User() { FullName = "По!пов Ар#тем Евгеньевич" },
            new User() { FullName = "Морозова Дарья Владимировна" },
            new User() { FullName = "Соколов Роман Лео$нидович" },
            new User() { FullName = "Волк%ова Анастасия Максимовна" },
            new User() { FullName = "Николаев Ден#ис Иль!ич" },
            new User() { FullName = "Романова Ксения Эдуардовна" },
            new User() { FullName = "Козлова Полина Валерьевна" },
            new User() { FullName = "Лебедев Антон Николаевич" },
            new User() { FullName = "Зайц&ева Вера Дмитри^евна" },
            new User() { FullName = "Сергеева Ири&на Станиславовна" },
            new User() { FullName = "Пономарев Глеб Сергеевич" },
            new User() { FullName = "Дмитриева Кристина Алексеевна" },
            new User() { FullName = "Тимофеев Ни%кита"},
        };


        // GET: api/<UserController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_users);
        }
    }
}
