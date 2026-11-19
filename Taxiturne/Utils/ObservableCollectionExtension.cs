using System.Collections.ObjectModel;

namespace Taxiturne.Utils
{
    public static class ObservableCollectionExtension
    {
        public static void RemplacerPar<T>(this ObservableCollection<T> collection, IEnumerable<T> elements)
        {
            collection.Clear();
            foreach (T element in elements)
            {
                collection.Add(element);
            }
        }
    }
}