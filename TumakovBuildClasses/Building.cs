using System;

namespace TumakovBuildClasses
{
    public class Building
    {
        private int buildingNumber;
        private double heightInMeters;
        private int floorsCount;
        private int apartmentsCount;
        private int entrancesCount;

        // Статический счётчик уникальных номеров зданий
        private static int lastBuildingNumber = 10000;

        // Конструктор теперь internal — доступен внутри сборки
        internal Building(double height, int floors, int apartments, int entrances)
        {
            this.buildingNumber = GenerateUniqueBuildingNumber();
            this.heightInMeters = height;
            this.floorsCount = floors;
            this.apartmentsCount = apartments;
            this.entrancesCount = entrances;
        }

        // Генерация уникального номера здания
        private int GenerateUniqueBuildingNumber()
        {
            return ++lastBuildingNumber;
        }

        // Расчёт дополнительной информации
        public double FloorHeight => heightInMeters / floorsCount;
        public int ApartmentsPerEntrance => apartmentsCount / entrancesCount;
        public int ApartmentsPerFloor => apartmentsCount / floorsCount;

        // Получение всей информации о здании
        public override string ToString()
        {
            return $"Здание номер {buildingNumber}\n" +
                   $"Высота: {heightInMeters}м\n" +
                   $"Этажность: {floorsCount}\n" +
                   $"Количество квартир: {apartmentsCount}\n" +
                   $"Подъездов: {entrancesCount}\n" +
                   $"Средняя высота этажа: {Math.Round(FloorHeight, 2)}м\n" +
                   $"Квартир в подъезде: {ApartmentsPerEntrance}\n" +
                   $"Квартир на этаже: {ApartmentsPerFloor}";
        }

        // Свойство для доступа к номеру здания (только чтение)
        public int BuildingNumber => buildingNumber;
    }
}
