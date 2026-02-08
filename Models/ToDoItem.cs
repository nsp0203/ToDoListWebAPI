using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        [EnumDataType(typeof(Constants.ItemPriorityLevel), ErrorMessage = "Select the Task Level")]
        public int TaskLevel { get; set; }

        [Required(ErrorMessage = "Define your Task Category")]
        [EnumDataType(typeof(Constants.ItemCategory), ErrorMessage = "Enter Proper Category Levels")]
        public int TaskCategory { get; set; }

        public Boolean isCompleted { get; set; }
    }
}