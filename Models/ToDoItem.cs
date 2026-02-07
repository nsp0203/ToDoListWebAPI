using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAPI.Models
{
    public class ToDoItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is Required")]
        public string Task { get; set; }

        [Required(ErrorMessage = "Task Description is Required")]
        public string TaskDescription { get; set; }

        public DateTime? AddedDate { get; set; }
        public DateTime? ModefiedDate { get; set; }

        [Required(ErrorMessage = "Define the Level of your Task")]
        public int TaskLevel { get; set; }

        [Required(ErrorMessage = "Define your Task Category")]
        public int TaskCategory { get; set; }
    }
}