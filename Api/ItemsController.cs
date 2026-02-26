using LapShop.Entities;
using LapShop.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LapShop.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        IItems _ClsItems;
        public ItemsController(IItems items)
        {
            _ClsItems = items;
        }

        /// <summary>
        /// Get All Items From Data Base
        /// </summary>
        /// <returns></returns>
        // GET: api/<ItemsController>
        [HttpGet]
        public ApiResponse Get()
        {
            ApiResponse newRespone = new ApiResponse();
            try
            {
                newRespone.Data = _ClsItems.GetItems();
                newRespone.Errors = null;
                newRespone.StatusCode = "200";
                return newRespone;

            }
            catch(Exception ex)
            {
                newRespone.Data = null;
                newRespone.Errors = ex.Message;
                newRespone.StatusCode = "502";
                return newRespone;
            }
        }

        /// <summary>
        /// Get Item By ItemId
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        // GET api/<ItemsController>/5
        [HttpGet("GetItemById/{id}")]
        public ApiResponse GetItemById(int id)
        {
            ApiResponse newRespone = new ApiResponse();

            try
            {
                newRespone.Data = _ClsItems.EditById(id);
                newRespone.Errors = null;
                newRespone.StatusCode = "200";
                return newRespone;

            }
            catch (Exception ex)
            {
                newRespone.Data = null;
                newRespone.Errors = ex.Message;
                newRespone.StatusCode = "502";
                return newRespone;
            }
        }

        // GET api/<ItemsController>/5
        [HttpGet("GetItemByCategory/{id}")]
        public ApiResponse GetItemByCategory(int id)
        {
            ApiResponse newRespone = new ApiResponse();

            try
            {
                newRespone.Data = _ClsItems.EditById(id);
                newRespone.Errors = null;
                newRespone.StatusCode = "200";
                return newRespone;

            }
            catch (Exception ex)
            {
                newRespone.Data = null;
                newRespone.Errors = ex.Message;
                newRespone.StatusCode = "502";
                return newRespone;
            }
        }

        // POST api/<ItemsController>
        [HttpPost]
        public ApiResponse Post([FromForm] VwItem items, [FromForm] List<IFormFile>? Files)
        {
            ApiResponse newRespone = new ApiResponse();

            try
            {
                _ClsItems.SaveItems(items, Files);
                newRespone.Data = "Done";
                newRespone.Errors = null;
                newRespone.StatusCode = "200";
                return newRespone;

            }
            catch (Exception ex)
            {
                newRespone.Data = null;
                newRespone.Errors = ex.Message;
                newRespone.StatusCode = "502";
                return newRespone;
            }

        }

        // POST api/<ItemsController>
        [HttpPost("Delete/{id}")]

        public ApiResponse Delete( int id)
        {
            ApiResponse newRespone = new ApiResponse();

            try
            {
                _ClsItems.Delete(id);
                newRespone.Data = "Done";
                newRespone.Errors = null;
                newRespone.StatusCode = "200";
                return newRespone;

            }
            catch (Exception ex)
            {
                newRespone.Data = null;
                newRespone.Errors = ex.Message;
                newRespone.StatusCode = "502";
                return newRespone;
            }
        }



    }
}
