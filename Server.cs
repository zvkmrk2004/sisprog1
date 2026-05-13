using System;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Text;
using System.IO;

namespace Projekat
{
    class Server
    {
        public static HttpClient client = new HttpClient();

        public static void StartServ()
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add($"http://localhost:8080/");
            listener.Start();
            Logger.Log("Server je pokrenut");
            Logger.Log($"http://localhost:8080/");

            Thread graceful = new Thread(() =>
            {
                Logger.Log("Shutdown: Press Q.");
                while (listener.IsListening)
                {
                        if (Console.ReadKey(true).Key == ConsoleKey.Q)
                        {
                            listener.Stop();
                        }
                }
            });
            graceful.IsBackground = true;
            graceful.Start();

            while (true)
            {
                try
                {
                    HttpListenerContext context = listener.GetContext();
                    ThreadPool.QueueUserWorkItem(new WaitCallback(Server.HandleRequest!), context);
                }
                catch (Exception)
                {
                    break;
                }
            }

            graceful.Join();
        }

        public static void HandleRequest(object state)
        {
            HttpListenerContext context = (HttpListenerContext)state;
            string query = context.Request.RawUrl!.Substring(1);

            if (string.IsNullOrEmpty(query))
            {
                string respStr = "<html><body><h1>Error 400: Bad Request!</h1><form id=\"forma\"><input type=\"text\" id=\"unos\" placeholder=\"ime slike\"><button id=\"search\">pretraga</button></form></body><script>document.getElementById('forma').onsubmit = (e) => { e.preventDefault(); const val = document.getElementById('unos').value; if (val) { window.location.href = '/' + encodeURIComponent(val); }};</script></html>";
                context.Response.ContentType = "text/html";
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                byte[] buff = Encoding.UTF8.GetBytes(respStr);
                context.Response.ContentLength64 = buff.Length;
                context.Response.OutputStream.Write(buff, 0, buff.Length);
                context.Response.OutputStream.Close();
                context.Response.Close();
                return;
            }

            Slika? slika = Program.cache[query];
            if (slika == null)
            {
                slika = Slika.ObradiSliku(query);
                //string inputPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\Slike", query));

                if (slika == null)
                {
                    string respStr = $"<html><body><h1>Error 404: Item not found!</h1></body></html>";
                    context.Response.ContentType = "text/html";
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    byte[] buff = Encoding.UTF8.GetBytes(respStr);
                    context.Response.ContentLength64 = buff.Length;
                    context.Response.OutputStream.Write(buff, 0, buff.Length);
                    context.Response.OutputStream.Close();
                    context.Response.Close();
                    Logger.Log($"Slika {query} nije pronadjena.");
                    return;
                }

                Program.cache.DodajStavku(query, slika);
            }

            string responseStirng = $"<html><body><img src='data:image/jpeg;base64,{Convert.ToBase64String(slika.GetData())}' /></body></html>";
            context.Response.ContentType = "text/html";
            context.Response.StatusCode = (int)HttpStatusCode.OK;
            byte[] buffer = Encoding.UTF8.GetBytes(responseStirng);
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            context.Response.Close();
            Logger.Log("Zahtev je uspesno obradjen! [memory: " + Program.cache.Count + "/" + Program.cache.maxSize + "]");
        }
    }
}