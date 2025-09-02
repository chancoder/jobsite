using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace JobSite.Web
{
    /// <summary>
    /// Configuration for caching
    /// </summary>
    public class CachingSection : ConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("CachingTimeSpan", IsRequired = true)]
        public TimeSpan CachingTimeSpan
        {
            get { return (TimeSpan)base["CachingTimeSpan"]; }
            set { base["CachingTimeSpan"] = value; }
        }
        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("FileExtensions", IsDefaultCollection = true, IsRequired = true)]
        public FileExtensionCollection FileExtensions
        {
            get { return ((FileExtensionCollection)base["FileExtensions"]); }
        }
    }

    /// <summary>
    /// List of available file extensions
    /// </summary>
    public class FileExtensionCollection : ConfigurationElementCollection
    {
        /// <summary>
        /// 
        /// </summary>
        public override ConfigurationElementCollectionType CollectionType
        {
            get
            {
                return ConfigurationElementCollectionType.AddRemoveClearMap;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public FileExtension this[int index]
        {
            get { return (FileExtension)BaseGet(index); }
            set
            {
                if (BaseGet(index) != null)
                {
                    BaseRemoveAt(index);
                }
                BaseAdd(index, value);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public new FileExtension this[string extension]
        {
            get { return (FileExtension)BaseGet(extension); }
            set
            {
                if (BaseGet(extension) != null)
                {
                    BaseRemove(extension);
                }
                BaseAdd(value);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        public void Add(FileExtension element)
        {
            BaseAdd(element);
        }
        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            BaseClear();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override ConfigurationElement CreateNewElement()
        {
            return new FileExtension();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((FileExtension)element).Extension;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        public void Remove(FileExtension element)
        {
            BaseRemove(element.Extension);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void Remove(string name)
        {
            BaseRemove(name);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void RemoveAt(int index)
        {
            BaseRemoveAt(index);
        }
    }

    /// <summary>
    /// Configuration for a file extension
    /// </summary>
    public class FileExtension : ConfigurationElement
    {
        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("Extension", IsRequired = true)]
        public string Extension
        {
            get { return (string)base["Extension"]; }
            set { base["Extension"] = value.Replace(".", ""); }
        }

        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("ContentType", IsRequired = true)]
        public string ContentType
        {
            get { return (string)base["ContentType"]; }
            set { base["ContentType"] = value; }
        }
    }
}
