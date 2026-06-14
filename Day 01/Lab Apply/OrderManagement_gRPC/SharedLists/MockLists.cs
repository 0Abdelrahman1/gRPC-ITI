using System;
using System.Collections.Generic;
using System.Text;

namespace SharedLists
{
    public static class MockLists
    {
        public static List<Item> items = new List<Item>
        {
            new Item { ItemId = 1, Quantity = 10, Price = 10.0 },
            new Item { ItemId = 2, Quantity = 5, Price = 20.0 },
            new Item { ItemId = 3, Quantity = 20, Price = 5.0 }
        };

        public static List<User> users = new List<User>
        {
            new User { UserId = 1, Balance = 100.0 },
            new User { UserId = 2, Balance = 50.0 },
            new User { UserId = 3, Balance = 200.0 }
        };
    }
}
