// See https://aka.ms/new-console-template for more information
using ProductAndSaleDataBaseFirst;

Console.WriteLine("Hello, World!");
ProductDataBaseFirstService productDataBase=new ProductDataBaseFirstService();
//productDataBase.view();
//productDataBase.create();
//productDataBase.update();
//productDataBase.delete();
SaleDataBaseFirsrService saleDataBaseFirsrService=new SaleDataBaseFirsrService();
saleDataBaseFirsrService.create();
saleDataBaseFirsrService.view();
