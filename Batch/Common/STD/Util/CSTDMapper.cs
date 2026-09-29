using IBatisNet.Common;
using IBatisNet.Common.Utilities;
using IBatisNet.DataMapper;
using IBatisNet.DataMapper.Configuration;
using IBatisNet.DataMapper.MappedStatements;
using IBatisNet.DataMapper.Scope;
using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Common.STD.Util
{
    [SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public class CSTDMapper
    {
        public static String SqlMapConfigLocation { get; set; }
        public static String SqlBatchMapConfigLocation { get; set; }
        private static volatile ISqlMapper _mapper = null;
        private static volatile ISqlMapper _BatchMapper = null;

        //FID.Ridwan: 202605015
        public static String SqlSpexMapConfigLocation { get; set; }
        private static volatile ISqlMapper _SpexMapper = null;

        public static String OracleSurroundingMapConfigLocation { get; set; }
        private static volatile ISqlMapper _SurroundingMapper = null;

        public static String SqlIfastMapConfigLocation { get; set; }
        private static volatile ISqlMapper _IfastMapper = null;

        public static String SqlIppcsMapConfigLocation { get; set; }
        private static volatile ISqlMapper _IppcsMapper = null;

        protected static void Configure(object value)
        {
            _mapper = null;
        }
        protected static void InitMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _mapper = builder.ConfigureAndWatch(SqlMapConfigLocation, handler);

            LongQueries lq = new LongQueries();
            lq.setDbProvider(_mapper.DataSource.DbProvider);
            _mapper.DataSource.DbProvider = lq;

        }

        protected static void InitBatchMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _BatchMapper = builder.ConfigureAndWatch(SqlBatchMapConfigLocation, handler);
        }

        //FID.Ridwan: 202605015
        protected static void InitSpexMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _SpexMapper = builder.ConfigureAndWatch(SqlSpexMapConfigLocation, handler);
        }

        protected static void InitSurroundingMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _SurroundingMapper = builder.ConfigureAndWatch(OracleSurroundingMapConfigLocation, handler);
        }

        protected static void InitIfastMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _IfastMapper = builder.ConfigureAndWatch(SqlIfastMapConfigLocation, handler);
        }

        protected static void InitIppcsMapper()
        {
            ConfigureHandler handler = new ConfigureHandler(Configure);
            DomSqlMapBuilder builder = new DomSqlMapBuilder();
            _IppcsMapper = builder.ConfigureAndWatch(SqlIppcsMapConfigLocation, handler);
        }

        public static ISqlMapper Instance()
        {
            if (_mapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_mapper == null) // double-check
                    {
                        InitMapper();
                    }
                }
            }
            return _mapper;
        }

        public static ISqlMapper BatchInstance()
        {
            if (_BatchMapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_BatchMapper == null) // double-check
                    {
                        InitBatchMapper();
                    }
                }
            }
            return _BatchMapper;
        }

        //FID.Ridwan: 202605015
        public static ISqlMapper SpexInstance()
        {
            if (_SpexMapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_SpexMapper == null) // double-check
                    {
                        InitSpexMapper();
                    }
                }
            }
            return _SpexMapper;
        }

        public static ISqlMapper SurroundingInstance()
        {
            if (_SurroundingMapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_SurroundingMapper == null) // double-check
                    {
                        InitSurroundingMapper();
                    }
                }
            }
            return _SurroundingMapper;
        }

        public static ISqlMapper IfastInstance()
        {
            if (_IfastMapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_IfastMapper == null) // double-check
                    {
                        InitIfastMapper();
                    }
                }
            }
            return _IfastMapper;
        }

        public static ISqlMapper IppcsInstance()
        {
            if (_IppcsMapper == null)
            {
                lock (typeof(SqlMapper))
                {
                    if (_IppcsMapper == null) // double-check
                    {
                        InitIppcsMapper();
                    }
                }
            }
            return _IppcsMapper;
        }


        public static ISqlMapper Get()
        {
            return Instance();
        }

        public static RequestScope GetSQLStatement(String MappId, Object param)
        {
            Boolean IsNotOpen = false;
            if (!_mapper.IsSessionStarted)
            {
                IsNotOpen = true;
                _mapper.OpenConnection();
            }
            IMappedStatement statement = CSTDMapper.Instance().GetMappedStatement(MappId);
            RequestScope scope = statement.Statement.Sql.GetRequestScope(statement, param, _mapper.LocalSession);
            if (IsNotOpen)
            {
                _mapper.CloseConnection();
            }
            return scope;
        }

    }




    public class LongQueries : LongQueriesDecorator
    {

        public LongQueries()
        {
        }
        public override void setCommandTimeout(IDbCommand cmd)
        {
            //cmd.CommandTimeout = 1000;  // here you can configure a value in the App.config
            cmd.CommandTimeout = 0; // unlimited
            cmd.Prepare();

        }
    }

    public abstract class LongQueriesDecorator : C_DbProvider
    {


        public abstract void setCommandTimeout(IDbCommand cmd);

        // implement all IDbProvider methods calling _iDbProvider.METHOD
        // ...
        // except for

        public override IDbCommand CreateCommand()
        {
            IDbCommand cmd = GetCreateCommand();
            // here you can call the delegate
            setCommandTimeout(cmd);
            return cmd;
        }
        // ...
    }
}
