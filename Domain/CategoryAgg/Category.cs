using Domain.CategoryAgg.Service;
using Domain.Shared;
using Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.CategoryAgg
{
    public class Category:AggregateRoot
    {


        public string Title { get;private set; }
        public Guid? ParentId { get; private set; }
        private readonly CategoryService _CategoryService;
        List<Category> Childs;
        public Category(string title, CategoryService CategoryService, Guid? ParentId = null)
        {
            _CategoryService = CategoryService;
            Guard(title,_CategoryService,ParentId);
            Title = title;
            ParentId = ParentId;
        }
        public void Guard (string Title ,CategoryService CategoryService, Guid? ParentId = null)
        {
            NullOrEmptyDomainDataException.CheckString(Title,nameof(Title));
            bool IsCategoryExist = CategoryService.IsCategoryExist(Id,ParentId);
            if (IsCategoryExist)
            {
               throw new DataIsDuplicatedExeption("this category with this parent id exist");
            }
        }
        public void Edit(string Title , Guid? ParentId = null)
        {
            Guard(Title, _CategoryService, ParentId);
            this.Title = Title;
            this.ParentId = ParentId;
        }
        public void AddChild(string Title)
        {
            var Child = new Category(Title,_CategoryService,this.Id);
            Childs.Add(Child);
        }
    }
}
