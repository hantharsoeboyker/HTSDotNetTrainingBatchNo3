// See https://aka.ms/new-console-template for more information
using ProductandSaleEFCoreModel;

Console.WriteLine("Hello, World!");
ProductEFCoreService productEFCoreService = new ProductEFCoreService();
productEFCoreService.view();
//productEFCoreService.create();
//productEFCoreService.update();
//productEFCoreService.delete();
SaleEFCoreService saleEfcorService=new SaleEFCoreService();
saleEfcorService.view();
saleEfcorService.create();