using LiteDB;
using VinotecaIA.Shared.Models;
using VinotecaIA.Shared.Helpers;
using System;
using System.Collections.Generic;

namespace VinotecaIA.API.Services
{
    public class VinotecaService
    {
        private readonly LiteDbService _dbService;
        private const string CollectionName = "Vinotecas";
        private const string LogFile = "error.log";
        private const string ClassName = "VinotecaService";

        public VinotecaService(LiteDbService dbService)
        {
            _dbService = dbService;
        }

        public void Add(Vinoteca vinoteca)
        {
            try
            {
                _dbService.Insert(CollectionName, vinoteca);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Add), ex);
            }
        }

        public IEnumerable<Vinoteca> GetAll()
        {
            try
            {
                return _dbService.GetAll<Vinoteca>(CollectionName);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetAll), ex);
                return new List<Vinoteca>();
            }
        }

        public Vinoteca? GetById(string id)
        {
            try
            {
                return _dbService.GetById<Vinoteca>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetById), ex);
                return null;
            }
        }

        public bool Update(Vinoteca vinoteca)
        {
            try
            {
                return _dbService.Update(CollectionName, vinoteca);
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
                return _dbService.Delete<Vinoteca>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Delete), ex);
                return false;
            }
        }
    }
}
