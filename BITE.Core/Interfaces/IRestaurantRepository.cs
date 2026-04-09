using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    internal interface IRestaurantRepository
    {
        Restaurant? GetById(int id);

        Restaurant? GetByName(string name);

        IEnumerable<Restaurant> GetAll();

        void Add(Restaurant restaurant);

        void Update(Restaurant restaurant);

        void Remove(Restaurant restaurant);
    }
}
