using LiteDB;
using VinotecaIA.Shared.Models;
using VinotecaIA.Shared.Helpers;
using System;
using System.Collections.Generic;

namespace VinotecaIA.API.Services
{
    public class VinoService
    {
        private readonly LiteDbService _dbService;
        private const string CollectionName = "Vinos";
        private const string ClassName = "VinoService";

        public VinoService(LiteDbService dbService)
        {
            _dbService = dbService;
        }

        public void Add(Vino vino)
        {
            try
            {
                _dbService.Insert(CollectionName, vino);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Add), ex);
            }
        }

        public IEnumerable<Vino> GetAll()
        {
            try
            {
                return _dbService.GetAll<Vino>(CollectionName);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetAll), ex);
                return new List<Vino>();
            }
        }

        public Vino? GetById(string id)
        {
            try
            {
                return _dbService.GetById<Vino>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetById), ex);
                return null;
            }
        }

        public bool Update(Vino vino)
        {
            try
            {
                return _dbService.Update(CollectionName, vino);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Update), ex);
                return false;
            }
        }

        public bool Delete(string id)
        {
            try
            {
                return _dbService.Delete<Vino>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Delete), ex);
                return false;
            }
        }
    }
}
