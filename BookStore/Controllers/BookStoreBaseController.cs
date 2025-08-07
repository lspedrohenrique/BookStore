using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class BookStoreBaseController : ControllerBase
{
}
