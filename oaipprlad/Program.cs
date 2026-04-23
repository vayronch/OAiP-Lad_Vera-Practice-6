using System;

namespace Clothing
{
    class Clothes
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public string Material { get; set; }
        public double Price { get; set; }

        public void ClothesInfo()
        {
            Console.WriteLine($"Название: '{Name}', Размер: {Size}, Материал: {Material}");
        }
        public void ShowPrice()
        {
            Console.WriteLine($"Начальная цена: {Price} EURO");
        }
        public virtual void BuyClothes()
        {
            Console.WriteLine("Одежда куплена");
        }
        public virtual void ReturnClothes()
        {
            Console.WriteLine("Одежда возвращена");
        }
        public void Wash()
        {
            Console.WriteLine("Одежда постирана");
        }
        public void Iron()
        {
            Console.WriteLine("Одежда поглажена");
        }
    }

    class TShirt : Clothes
    {
        public string SleeveType { get; set; }
        public string PrintOn { get; set; }
        public override void BuyClothes()
        {
            Console.WriteLine($"Футболка '{Name}' куплена. Тип рукава: {SleeveType}");
        }
        public override void ReturnClothes()
        {
            Console.WriteLine($"Футболка '{Name}' с принтом '{PrintOn}' возвращена");
        }
        public new void Wash()
        {
            Console.WriteLine("Футболка постирана в стиральной машине в деликатном режиме");
        }
        public new void Iron()
        {
            Console.WriteLine("Футболка поглажена утюгом на низкой температуре");
        }

    }
    class Program
    {
        static void Main()
        {
            var tshirt = new TShirt
            {
                Name = "Даттебае бака",
                Size = 52,
                Material = "Синтетика",
                Price = 6714.88,
                SleeveType = "Короткий рукав",
                PrintOn = "Аниме"
            };

            tshirt.BuyClothes();
            tshirt.ReturnClothes();
            tshirt.Wash();
            tshirt.Iron();
            tshirt.ClothesInfo();
            tshirt.ShowPrice();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}