using System.Runtime.InteropServices.ComTypes;
using MyTodo_Application.Models;
using MyTodo_Application.ViewModel;

namespace MyTodo_Application.Extension
{
    public static class Status_Mapping
    {
      public static Statuss ViewModel(this StatusViewModel vm)
        {
            var data = new Statuss
            {
               
                Name = vm.Name
            };
            return data;
        }

        public static List<StatusViewModel> Maptoviewmodel(this List<Statuss> list)
        {
            var data = list.Select(a => new StatusViewModel
            {
                SId = a.SId,
                Name = a.Name
            }).ToList();

            return data;
        }

        public static StatusViewModel Maptomodel(this Statuss SId)
        {
            var data = new StatusViewModel
            {
                SId = SId.SId,
                Name = SId.Name

            };
            return data;
        }

        public static Statuss ViewModeltomodel(this StatusViewModel vm)
        {
            return new Statuss

            {
                SId = vm.SId
            };
        }




    }


}
