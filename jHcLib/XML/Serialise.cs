namespace jHcLib.XML
{
    using jHcLib.Interfaces;
    using NynaeveLib.XML;

    /// <summary>
    /// Management class which is used to serialise the XML classes. 
    /// </summary>
    public static class Serialise
    {
        /// <summary>
        /// Serialise the summary data.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="dataRoot">The data root object.</param>
        /// <param name="logger">The program logger</param>
        /// <param name="jobName">
        /// The name of the job, this will be included in any log output.
        /// </param>
        public static void Run<T>(
            string fileName,
            T dataRoot,
            IJHcLogger logger,
            string jobName)
        {
            try
            {
                XmlFileIo.WriteXml(
                     dataRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the {jobName} file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the {jobName} file: {ex.XmlMessage}");
            }
        }
    }
}
