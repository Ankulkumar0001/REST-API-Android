using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rest_Api_For_Android_Practice.modal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Rest_Api_For_Android_Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        DatabaseConnection connection;
        public UserController(DatabaseConnection connection) {
        
            this.connection = connection;
        }

        [HttpPost("post")]
        public IActionResult Userpost([FromForm] user_table data)
        {
            ReponseModal reponse = new ReponseModal();

            if (string.IsNullOrWhiteSpace(data.name) ||
                string.IsNullOrWhiteSpace(data.email) ||
                string.IsNullOrWhiteSpace(data.mobile) ||
                string.IsNullOrWhiteSpace(data.college))
            {
               
                reponse.message = "All fields are mandatory!";
                reponse.data = null;
                return BadRequest(reponse);
            }
            else
            {
                try
                {
                    connection.user_table.Add(data);
                    connection.SaveChanges();
                    reponse.message = "Data Inerted Successfully👍🏿";
                    reponse.data = data;
                    return Ok(reponse);
                }
                catch (Exception ex) {
                    reponse.message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    reponse.data = null;
                    return StatusCode(500,reponse);
                }
            }
            
        }

        [HttpGet("allposts")]
        public IActionResult AllPosts()
        {
            try
            {
                var alldata = connection.user_table.ToList();
                return Ok(alldata);

            }
            catch (Exception ex) { 
            
                return BadRequest(ex.Message);
            }
           
        }

        [HttpGet("post/{id}")]
        public IActionResult GetPost(int id)
        {
            try
            {
                var data = connection.user_table.Find(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deletepost/{id}")]

        public IActionResult DeletePost(int id)
        {
            ReponseModal reponse = new ReponseModal();
            var data = connection.user_table.Find(id);
            try
            {
                connection.Remove(data);
                connection.SaveChanges();
                reponse.message = "User data delete Successfully";
                reponse.data = data;
                return Ok(reponse);
            }
            catch (Exception ex) {
                reponse.message = ex.Message;
                reponse.data = data;
                return Ok(reponse);
               
            }
        }

        [HttpPatch("updateuser")]
        public IActionResult UpdateUser([FromForm] user_table newdata)
        {
            try
            {
                connection.user_table.Update(newdata);
                connection.SaveChanges();
                ReponseModal reponse = new ReponseModal();
                reponse.message = "User Updated";
                reponse.data = newdata;
                return Ok(reponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
