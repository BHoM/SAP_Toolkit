/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BH.oM.Base;
using System.Xml.Serialization;
using BH.oM.Base.Attributes;

namespace BH.oM.Environment.SAP.XML
{
    [Serializable]
    [XmlRoot(ElementName = "Wind-Turbine", IsNullable = false)]
    [NoAutoConstructor]
    public class WindTurbine : BHoMObject
    {
        [Description("Wind turbine manufacturer name.")]
        [XmlElement(ElementName = "Wind-Turbine-Manufacturer-Name")]
        public virtual string ManufacturerName { get; set; } = null;

        [Description("Wind turbine certificate.")]
        [XmlElement(ElementName = "Wind-Turbine-Certificate")]
        public virtual string Certificate { get; set; } = null;

        [Description("Wind turbine rotor diameter in metres.")]
        [XmlElement(ElementName = "Wind-Turbine-Rotor-Diameter")]
        public virtual string RotorDiameter { get; set; } = null;

        [Description("Wind turbine hub height above building in metres.")]
        [XmlElement(ElementName = "Wind-Turbine-Hub-Height")]
        public virtual string HubHeight { get; set; } = null;

    }
}




