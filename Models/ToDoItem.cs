using System;
using System.Collections.Generic;
using System.Text;

namespace ToDo_List.Models
{
  public class ToDoItem
  {
    /// <summary>
    /// Gets or sets the checked status of each item
    /// </summary>
    public bool IsChecked { get; set; }

    /// <summary>
    /// Gets or sets the content of the to-do item
    /// </summary>
    public string? Content { get; set; }
  }
}