using System;
using System.Collections;

namespace TumakovBuildClasses
{
    public class Creator
    {
        // Закрытый конструктор — класс нельзя инстанцировать
        private Creator() { }

        // Хеш-таблица для хранения зданий (ключ — номер здания)
        private static Hashtable buildings = new Hashtable();

        // Фабричный метод: создание здания по основным параметрам
        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            var building = new Building(height, floors, apartments, entrances);
            buildings[building.BuildingNumber] = building;
            return building;
        }

        // Перегруженный фабричный метод: высота не указана (по умолчанию 3м на этаж)
        public static Building CreateBuild(int floors, int apartments, int entrances)
        {
            double height = floors * 3.0;
            return CreateBuild(height, floors, apartments, entrances);
        }

        // Перегруженный фабричный метод: только этажность и квартиры (1 подъезд)
        public static Building CreateBuild(int floors, int apartments)
        {
            return CreateBuild(floors, apartments, 1);
        }

        // Метод удаления здания по номеру
        public static bool RemoveBuild(int buildingNumber)
        {
            if (buildings.ContainsKey(buildingNumber))
            {
                buildings.Remove(buildingNumber);
                return true;
            }
            return false;
        }

        // Метод получения здания по номеру
        public static Building GetBuild(int buildingNumber)
        {
            return (Building)buildings[buildingNumber];
        }

        // Метод вывода всех зданий
        public static void PrintAllBuildings()
        {
            Console.WriteLine("Список всех зданий:");
            foreach (var key in buildings.Keys)
            {
                Console.WriteLine(buildings[key]);
                Console.WriteLine();
            }
        }
    }
}
