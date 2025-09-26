using LiteDB;
using VinotecaIA.Shared.Models;
using VinotecaIA.Shared.Helpers;
using System;
using System.Collections.Generic;

namespace VinotecaIA.API.Services
{
    public class EstanteriaService
    {
        private readonly LiteDbService _dbService;
        private const string CollectionName = "Estanterias";
        private const string LogFile = "error.log";
        private const string ClassName = "EstanteriaService";

        public EstanteriaService(LiteDbService dbService)
        {
            _dbService = dbService;
        }

        public void Add(Estanteria estanteria)
        {
            try
            {
                _dbService.Insert(CollectionName, estanteria);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Add), ex);
            }
        }

        public IEnumerable<Estanteria> GetAll()
        {
            try
            {
                return _dbService.GetAll<Estanteria>(CollectionName);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetAll), ex);
                return new List<Estanteria>();
            }
        }

        public Estanteria? GetById(string id)
        {
            try
            {
                return _dbService.GetById<Estanteria>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(GetById), ex);
                return null;
            }
        }

        public bool Update(Estanteria estanteria)
        {
            try
            {
                return _dbService.Update(CollectionName, estanteria);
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
                return _dbService.Delete<Estanteria>(CollectionName, id);
            }
            catch (Exception ex)
            {
                LogHelper.Log("ERROR", ClassName, nameof(Delete), ex);
                return false;
            }
        }
    }
}
