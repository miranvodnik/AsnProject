//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule parameter-array
	//

	[DataContract]
	public class	parameter_array : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule parameter-array
		public enum production_kind : ushort	// enumerated production(s) of syntax rule parameter-array
		{
			g_parameter_array_1 = 1,	// attributes-optional params array-type identifier

		};
		#endregion
		#region production markers associated with the syntax rule parameter-array

		// markers associated with production: parameter-array -> attributes-optional params array-type identifier

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_array_type,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule parameter-array

		// Constructor declaration(s) associated with production(s) of syntax rule parameter-array

		//
		// Constructor associated with the following production(s)
		// parameter-array -> attributes-optional params array-type identifier

		//

		public parameter_array (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, array_type p_array_type, identifier p_identifier) : base ((uint) ProductionID._parameter_array_ID, (uint) production_kind.g_parameter_array_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_params = p_token;
			children[2] = m_array_type = p_array_type;
			children[3] = m_identifier = p_identifier;
		}

		public parameter_array () { }

		// Copy constructor

		public parameter_array (parameter_array p_parameter_array) : base (p_parameter_array.id, p_parameter_array.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_parameter_array.appInfo;
			switch ((production_kind) p_parameter_array.kind)
			{
				case production_kind.g_parameter_array_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_parameter_array.m_attributes_optional != null) ? new attributes_optional (p_parameter_array.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_params = (p_parameter_array.m_params != null) ? new SyntaxTreeToken (p_parameter_array.m_params) : null) != null) m_params.parent = this;
					if ((children [2] = m_array_type = (p_parameter_array.m_array_type != null) ? new array_type (p_parameter_array.m_array_type) : null) != null) m_array_type.parent = this;
					if ((children [3] = m_identifier = (p_parameter_array.m_identifier != null) ? new identifier (p_parameter_array.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "parameter_array" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new parameter_array (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_params?.Dispose ();
			m_array_type?.Dispose ();
			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule parameter-array

		// Content changing function(s) associated with production(s) of syntax rule parameter-array

		//
		// Content changing function associated with following production(s)
		// parameter-array -> attributes-optional params array-type identifier

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, array_type p_array_type, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_parameter_array_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_params = p_token;
			children [2] = m_array_type = p_array_type;
			children [3] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule parameter-array
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_params != null) && m_params.checkInclusion (element) ||
				(m_array_type != null) && m_array_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule parameter-array

		//
		// emit production tree node associated with any production of syntax rule parameter-array
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_parameter_array_1:
					// emit syntax tree node associated with production
					// parameter-array: attributes-optional params array-type identifier

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_params.Emit (depth - 1);
					s += " ";
					s += m_array_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule parameter-array
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "parameter_array (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_parameter_array_1:
					// emit syntax tree node associated with production
					// parameter-array: attributes-optional params array-type identifier

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "params";
					s += ' ';
					s += m_array_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule parameter-array

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-array with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			parameter_array.production_kind kind = (parameter_array.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case parameter_array.production_kind.g_parameter_array_1:
					// traverse syntax tree node associated with production
					// parameter-array: attributes-optional params array-type identifier

						m_attributes_optional.Visit (visitor, appData);
						m_params.Visit (visitor, appData);
						m_array_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_params?.reparent (this);
			m_array_type?.reparent (this);
			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule parameter-array
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_params = null;
			m_array_type = null;
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule parameter-array

		// counter of all nodes associated with syntax rule parameter-array
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule parameter-array
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_params")] public SyntaxTreeToken m_params { get; private set; }
		[DataMember (Name = "m_array_type")] public array_type m_array_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule parameter-array

		// delegate function (callback) prototype associated with syntax rule parameter-array
		public delegate bool parameter_array_Callback (SyntaxTreeCallbackReason reason, parameter_array.production_kind kind, parameter_array p_parameter_array);

		// event associated with syntax rule parameter-array
		public event parameter_array_Callback parameter_array_Event;

		// event trigger associated with syntax rule parameter-array
		public bool Raise_parameter_array_Event (SyntaxTreeCallbackReason reason, parameter_array.production_kind kind, parameter_array p_parameter_array)
		{
			bool? status = parameter_array_Event?.Invoke (reason, kind, p_parameter_array);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule parameter-array
		//
		// traverse syntax tree node associated with any production of syntax rule parameter-array
		//

		public void Traverse (parameter_array p_parameter_array)
		{
			if (p_parameter_array.isLocked())
				return;
			p_parameter_array.dolock();
			parameter_array.production_kind kind = (parameter_array.production_kind) p_parameter_array.kind;
			p_parameter_array.turn_reset ();
			if (Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_parameter_array))
			switch (kind)
			{
				case parameter_array.production_kind.g_parameter_array_1:
					// traverse syntax tree node associated with production
					// parameter-array: attributes-optional params array-type identifier

					if (Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_array))
						Traverse (p_parameter_array.m_attributes_optional);
					p_parameter_array.turn_inc ();
					if (Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_array))
						Traverse (p_parameter_array.m_array_type);
					p_parameter_array.turn_inc ();
					if (Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_array))
						Traverse (p_parameter_array.m_identifier);
					p_parameter_array.turn_inc ();
					Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_array);
				break;
			}
			Raise_parameter_array_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_parameter_array);
			p_parameter_array.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-array
		//

		public void TraverseCommon (parameter_array p_parameter_array)
		{
			parameter_array.production_kind kind = (parameter_array.production_kind) p_parameter_array.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_parameter_array))
			switch (kind)
			{
				case parameter_array.production_kind.g_parameter_array_1:
					// traverse syntax tree node associated with production
					// parameter-array: attributes-optional params array-type identifier

						TraverseCommon (p_parameter_array.m_attributes_optional);
						TraverseCommon (p_parameter_array.m_params);
						TraverseCommon (p_parameter_array.m_array_type);
						TraverseCommon (p_parameter_array.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_parameter_array);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule parameter-array

		//
		// create syntax tree node associated with production
		// parameter-array: attributes-optional params array-type identifier

		//

		public parameter_array parameter_array_1 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, array_type p_array_type, identifier p_identifier)
		{
			parameter_array p_parameter_array_ref = new parameter_array(p_attributes_optional, p_token, p_array_type, p_identifier);
			p_attributes_optional.parent = p_parameter_array_ref;
			p_token.parent = p_parameter_array_ref;
			p_array_type.parent = p_parameter_array_ref;
			p_identifier.parent = p_parameter_array_ref;
			Raise_parameter_array_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_array.production_kind.g_parameter_array_1, p_parameter_array_ref);
			return p_parameter_array_ref;
		}
		#endregion
	};
}
