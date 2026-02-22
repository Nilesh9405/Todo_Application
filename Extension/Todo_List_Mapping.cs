using MyTodo_Application.Models;
using MyTodo_Application.ViewModel;

namespace MyTodo_Application.Extension
{
    public static class Todo_List_Mapping
    {
        public static Todo_List ViewModel(this Todo_ListViewModel td)
        {
            
            
            var data = new Todo_List {
                Title = td.Title,
                Description = td.Description,
                CreatedDate = td.CreatedDate,
            };
            return data;
        }


        public static List<Todo_ListViewModel> ModelView(this List<Todo_List> list)
        {
            var a = new List<Todo_ListViewModel>();
            foreach (var item in list)
            {
                a.Add(new Todo_ListViewModel
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description,
                    CreatedDate = item.CreatedDate
                });
            }

            return a;


        } 


        public static  Todo_ListViewModel ViewModl(this Todo_List td)
        {
            var data = new Todo_ListViewModel
            {
                Id = td.Id,
                Title = td.Title,
                Description = td.Description,
                CreatedDate = td.CreatedDate,
            };
            return data;    
        }

        public static Todo_List Viewmodeltomodel(this Todo_ListViewModel list)
        {
            var data = new Todo_List
            {
                Id=list.Id, 
                Title = list.Title,
                Description = list.Description,
                CreatedDate = list.CreatedDate,
            };
            return data;
        }

        public static Todo_ListViewModel Maptomodel(this Todo_List id)
        {
            var data = new Todo_ListViewModel
            {
                Id = id.Id,
                Title=id.Title,
                Description = id.Description,   
                CreatedDate = id.CreatedDate
               
            };
            return data;
        }

        public static Todo_List ToDeleteEntity(this Todo_ListViewModel vm)
        {
            return new Todo_List
            {
                Id = vm.Id
            };
        }

    }

}
