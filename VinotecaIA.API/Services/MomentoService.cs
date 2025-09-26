using LiteDB;
using VinotecaIA.Shared.Models;
using VinotecaIA.Shared.Helpers;
using System;
using System.Collections.Generic;

namespace VinotecaIA.API.Services
{
    public class MomentoService
    {
        private readonly LiteDbService _dbService;
        private const string CollectionName = "Momentos";
        private const string LogFile = "error.log";
        private const string ClassName = "MomentoService";

        public MomentoService(LiteDbService dbService)
        {
            _dbService = dbService;
        }

        public void Add(Momento momento)
        {
            try
            {
                _dbService.Insert(CollectionName, momento);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Add), ex);
            }
        }

        public IEnumerable<Momento> GetAll()
        {
            try
            {
                return _dbService.GetAll<Momento>(CollectionName);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetAll), ex);
                return new List<Momento>();
            }
        }

        public Momento? GetById(string id)
        {
            try
            {
                return _dbService.GetById<Momento>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetById), ex);
                return null;
            }
        }

        public bool Update(Momento momento)
        {
            try
            {
                return _dbService.Update(CollectionName, momento);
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
                return _dbService.Delete<Momento>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Delete), ex);
                return false;
            }
        }
    }
}
