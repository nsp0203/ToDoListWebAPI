using System;
using System.Linq;
using System.Net;
using System.Web.Http;
using WebAPI.DBContext;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    public class ToDoItemsController : ApiController
    {
        private readonly DBCon databaseContext;
        public ResponseHandler responseHandler;

        public ToDoItemsController()
        {
            databaseContext = new DBCon();
        }

        #region Get All Tasks According to Task Category
        [HttpGet]
        [Route("api/GetAllTasks")]
        public IHttpActionResult GetAllTasks(int inputCategory)
        {
            try
            {
                var Task = databaseContext.ToDoItems.ToList()
                    .Where(x => x.TaskCategory.Equals(inputCategory))
                    .OrderByDescending(x => x.TaskLevel)
                    .ThenByDescending(x => x.AddedDate)
                    .Select(x => new { x.Id, x.Task, x.TaskDescription, x.AddedDate, x.ModefiedDate, x.isCompleted, TaskLevel = ((Constants.ItemPriorityLevel)x.TaskLevel).ToString(), Category = ((Constants.ItemCategory)x.TaskCategory).ToString() })
                    .ToList();
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = Task.Count == 0 ? "Items are Not Present" : "Items retrieved Successfully", Data = Task };
                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion

        #region Get Task By ID
        [HttpGet]
        [Route("api/GetTaskById")]
        public IHttpActionResult GetTaskById(int id)
        {
            try
            {
                var Task = databaseContext.ToDoItems.Select(x => new { x.Id, x.Task, x.TaskDescription, x.AddedDate, x.ModefiedDate, TaskLevel = ((Constants.ItemPriorityLevel)x.TaskLevel).ToString(), Category = ((Constants.ItemCategory)x.TaskCategory).ToString() }).FirstOrDefault(x => x.Id == id);
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = Task != null ? "Task Details Retrieved Successfully" : "Task Details are not Available", Data = Task };
                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion


        #region Add Task
        [HttpPost]
        [Route("api/AddTask")]
        public IHttpActionResult AddTask(ToDoItem toDoItem)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var Error = ModelState.Values.SelectMany(v => v.Errors).Where(e => !string.IsNullOrWhiteSpace(e.ErrorMessage)).Select(v => v.ErrorMessage).FirstOrDefault();
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.BadRequest, Message = Error };
                }
                else
                {
                    toDoItem.AddedDate = DateTime.Now;
                    databaseContext.ToDoItems.Add(toDoItem);
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Item has been Added Successfully" };
                }
                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion

        #region Edit Task
        [HttpPut]
        [Route("api/EditTask")]
        public IHttpActionResult EditTask(int id, ToDoItem toDoItem)
        {
            try
            {
                var taskToBeUpdated = databaseContext.ToDoItems.FirstOrDefault(x => x.Id == id);
                if (!ModelState.IsValid)
                {
                    var Error = ModelState.Values.SelectMany(v => v.Errors).Where(e => !string.IsNullOrWhiteSpace(e.ErrorMessage)).Select(v => v.ErrorMessage).FirstOrDefault();
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.BadRequest, Message = Error };
                }
                else if (taskToBeUpdated == null)
                {
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.NoContent, Message = "Task Not Found" };
                }
                else
                {
                    taskToBeUpdated.Task = toDoItem.Task;
                    taskToBeUpdated.TaskDescription = toDoItem.TaskDescription;
                    taskToBeUpdated.ModefiedDate = DateTime.Now;
                    taskToBeUpdated.TaskLevel = toDoItem.TaskLevel;
                    taskToBeUpdated.TaskCategory = toDoItem.TaskCategory;
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Task Updated Successfully", Data = taskToBeUpdated };
                }

                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion

        #region Delete Task
        [HttpDelete]
        [Route("api/DeleteTask")]
        public IHttpActionResult DeleteTask(int id)
        {
            try
            {
                var Task = databaseContext.ToDoItems.FirstOrDefault(x => x.Id == id);
                if (Task == null)
                {
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.NotFound, Message = "Task Not Found" };
                }
                else
                {
                    databaseContext.ToDoItems.Remove(Task);
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Task has been deleted successfully" };
                }
                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion

        #region Complete Task
        [HttpPut]
        [Route("api/TaskCompleted")]
        public IHttpActionResult TaskCompleted(int id)
        {
            try
            {
                var task = databaseContext.ToDoItems.FirstOrDefault(x => x.Id == id);
                if (task != null)
                {
                    if (task.isCompleted)
                    {
                        responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Task is already completed" };
                    }
                    else
                    {
                        task.isCompleted = true;
                        databaseContext.SaveChanges();
                        responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Task has been completed" };
                    }
                }
                else
                {
                    responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.OK, Message = "Task is not available" };
                }
                return Ok(responseHandler);
            }
            catch (Exception ex)
            {
                responseHandler = new ResponseHandler { ResponseCode = (int)HttpStatusCode.InternalServerError, Message = "Exception has been occurred " + ex.Message };
                return Ok(responseHandler);
            }
        }
        #endregion
    }
}
