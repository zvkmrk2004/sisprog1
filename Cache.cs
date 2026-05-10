using System.Collections.Concurrent;

namespace Projekat
{
    public class Cache
    {
        public readonly long maxSize = 1048576; // 1MB
        public readonly ConcurrentDictionary<string, Slika> kes = new ConcurrentDictionary<string, Slika>();
        public object lockObj = new();

        public Cache()
        {

        }
        public Cache(int lim)
        {
            maxSize = lim;
        }

        public long Count
        {
            get
            {
                long e = 0;
                foreach (var Key in kes.Keys)
                    e += kes[Key].Size;
                return e;
            }
        }

        public string? MaxKey
        {
            get
            {
                if (kes.IsEmpty) return null;
                return kes.MaxBy(x => x.Value.Size).Key;
            }
        }
        public void DodajStavku(string link, Slika slika)
        {
            //if(slika.Size > maxSize)
            //    throw new Exception("Velicina gifa veca od kesa");
            lock (lockObj)
            {
                while (this.Count + slika.Size > maxSize)
                {
                    string? key = this.MaxKey;

                    if (key != null)
                        kes.TryRemove(key, out _);
                    else
                        break;
                }

                kes[link] = slika;
            }
        }

        protected Slika? Find(string link)
        {
            lock (lockObj)
            {
                if (kes.ContainsKey(link))
                {
                    Console.WriteLine("Gif se nalazi u kesu.");
                    return kes[link];
                }
                Console.WriteLine("Gif se ne nalazi u kesu.");
                return null;
            }
        }

        public void RemoveItem(string link)
        {
            lock (lockObj)
            {
                if (kes.ContainsKey(link))
                {
                    kes.TryRemove(link, out _);
                }
            }
        }

        public Slika? this[string link]
        {
            get { return Find(link); }
        }
    }
}