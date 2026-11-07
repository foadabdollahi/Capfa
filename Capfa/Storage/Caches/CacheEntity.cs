using System;
using System.Collections.Generic;
using System.Text;

namespace Capfa.Storage.Caches
{
    /// <summary>
    /// رکورد حافظه موقت
    /// </summary>
    public class CacheEntity
    {
        /// <summary>
        /// کلید
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// مقدار
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// زمان انقضا
        /// </summary>
        public DateTimeOffset AbsoluteExpiration { get; set; }

        /// <summary>
        /// منقضی شده است
        /// </summary>
        public bool IsExpired
        {
            get
            {
                DateTimeOffset now = DateTime.Now.ToUniversalTime();
                return AbsoluteExpiration.Subtract(now).TotalMilliseconds < 0;
            }
        }

        /// <summary>
        /// داده حافظه موقت
        /// </summary>
        /// <param name="key">کلید حافظه موقت</param>
        /// <param name="value">مقدار</param>
        public CacheEntity(string key, string value)
        {
            this.Key = key;
            this.Value = value;
        }
    }
}
