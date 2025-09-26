using LiteDB;

namespace VinotecaIA.API.Services
{
    public class LiteDbService
    {
        private readonly LiteDatabase _db;

        public LiteDbService(string databasePath = "vinoteca.db")
        {
            _db = new LiteDatabase(databasePath);
        }

        public void Insert<T>(string collectionName, T item)
        {
            var col = _db.GetCollection<T>(collectionName);
            col.Insert(item);
        }

        public IEnumerable<T> GetAll<T>(string collectionName)
        {
            var col = _db.GetCollection<T>(collectionName);
            return col.FindAll();
        }

        public T? GetById<T>(string collectionName, BsonValue id)
        {
            var col = _db.GetCollection<T>(collectionName);
            return col.FindById(id);
        }

        public bool Update<T>(string collectionName, T item)
        {
            var col = _db.GetCollection<T>(collectionName);
            return col.Update(item);
        }

        public bool Delete<T>(string collectionName, BsonValue id)
        {
            var col = _db.GetCollection<T>(collectionName);
            return col.Delete(id);
        }
    }
}
