// See https://aka.ms/new-console-template for more information
using ProductandSaleDapper;

Console.WriteLine("Hello, World!");
//ProductDapper productDapper = new ProductDapper();
//productDapper.view();
//productDapper.create();
//productDapper.update();
//productDapper.delete();

SaleDapper saleDapper = new SaleDapper();
saleDapper.View();
saleDapper.Create();


