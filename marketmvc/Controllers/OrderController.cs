using marketmvc.Data;
using marketmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace marketmvc.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context; // appdbcontext inject ediliyor. _context ile veritabanına erişiyoruz

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // Sepeti Gör

        public async Task<IActionResult> Cart()
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (cart == null)
                return View(new List<Products>());

            List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart);

            var products = await _context.Products
                .Where(x => cartItems.Contains(x.ProductId))
                .ToListAsync();

            ViewBag.CartItems = cartItems;
            return View(products);
        }

        //public async Task<IActionResult> Cart()
        //{
        //    var cart = HttpContext.Session.GetString("Cart"); // session'daki kart anahtarına baktı. ProductControllerdaki AddToCard'ta kaydetmistik
        //    if (cart == null) //sessionda product list olmalı. ([3,5,3,7] gibi) boşsa boş liste gönderir.
        //        return View(new List<Products>());

        //    List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart);
        //    var products = await _context.Products   //sepetteki id'lere gore urunleri çekiyor. 
        //        .Where(x => cartItems.Contains(x.ProductId))
        //        .ToListAsync();

        //    return View(products); //urun listesini view'a gönderiyor gosterilmesi icin.
        //}


        public IActionResult AddToCart(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");
            List<int> cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<int>>(cart)
                : new List<int>();

            cartItems.Add(productId);
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems));
            return RedirectToAction("Index", "Product");
        }

        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (cart != null)
            {
                List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart);
                cartItems.Remove(productId);
                HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems));
            }
            return RedirectToAction("Cart");
        }

        public IActionResult AddOneMore(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");
            List<int> cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<int>>(cart)
                : new List<int>();

            cartItems.Add(productId);
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems));
            return RedirectToAction("Cart");
        }


        // Sepetten Ürün Çıkar
        //public IActionResult RemoveFromCart(int productId)
        //{
        //    var cart = HttpContext.Session.GetString("Cart");
        //    if (cart != null)
        //    {
        //        List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart); //sessiondan listeyi alır, 
        //        cartItems.Remove(productId);                                            // o product id'yi siler
        //        HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems)); // session'a geri yazar
        //    }
        //    return RedirectToAction("Cart"); //silme bittiğinde sepet sayfasını yeniden acar.
        //}

        public IActionResult RemoveAllFromCart(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (cart != null)
            {
                List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart);
                cartItems.RemoveAll(x => x == productId);
                HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems));
            }
            return RedirectToAction("Cart");
        }

        // Siparişi Tamamla
        [HttpPost]
        public async Task<IActionResult> CompleteOrder(string orderAddress, DateTime orderDate)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Employee");

            var cart = HttpContext.Session.GetString("Cart");
            if (cart == null)
                return RedirectToAction("Cart");

            List<int> cartItems = JsonConvert.DeserializeObject<List<int>>(cart);

            // Order oluştur
            var order = new Orders
            {
                OrderDate = orderDate,
                OrderAddress = orderAddress,
                CustomerId = customerId.Value
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // OrderItems oluştur (distinct ile aynı ürün tek kayıt)
            var distinctItems = cartItems.Distinct().ToList();
            foreach (var productId in distinctItems)
            {
                var orderItem = new OrderItems
                {
                    OrderId = order.OrderId,
                    ProductId = productId,
                    Count = cartItems.Count(x => x == productId)
                };
                _context.OrderItems.Add(orderItem);
            }
            await _context.SaveChangesAsync();

            // Toplam fiyatı sepet temizlenmeden önce hesapla
            var products = await _context.Products
                .Where(x => cartItems.Contains(x.ProductId))
                .ToListAsync();

            var totalPrice = products.Sum(x => x.Price * cartItems.Count(c => c == x.ProductId));

            // Sepeti temizle
            HttpContext.Session.Remove("Cart");

            TempData["OrderSuccess"] = "true";
            TempData["TotalPrice"] = totalPrice.ToString("F2");
            TempData["OrderDate"] = orderDate.ToString("dd.MM.yyyy HH:mm");

            return RedirectToAction("Cart");
        }
    }
}
