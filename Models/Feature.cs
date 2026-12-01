using System.Collections.Generic;
using System;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
	public class Feature
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public string Image { get; set; }
		public string MetaDescription { get; set; }
		public string SortOrder { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime LastModified { get; set; }
	}
}
