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
	// class associated with syntax rule fixed-parameter
	//

	[DataContract]
	public class	fixed_parameter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-parameter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-parameter
		{
			g_fixed_parameter_1 = 1,	// attributes-optional parameter-modifier-optional type identifier default-argument-optional

		};
		#endregion
		#region production markers associated with the syntax rule fixed-parameter

		// markers associated with production: fixed-parameter -> attributes-optional parameter-modifier-optional type identifier default-argument-optional

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_parameter_modifier_optional,
			m_type,
			m_identifier,
			m_default_argument_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-parameter

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-parameter

		//
		// Constructor associated with the following production(s)
		// fixed-parameter -> attributes-optional parameter-modifier-optional type identifier default-argument-optional

		//

		public fixed_parameter (attributes_optional p_attributes_optional, parameter_modifier_optional p_parameter_modifier_optional, type p_type, identifier p_identifier, default_argument_optional p_default_argument_optional) : base ((uint) ProductionID._fixed_parameter_ID, (uint) production_kind.g_fixed_parameter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_parameter_modifier_optional = p_parameter_modifier_optional;
			children[2] = m_type = p_type;
			children[3] = m_identifier = p_identifier;
			children[4] = m_default_argument_optional = p_default_argument_optional;
		}

		public fixed_parameter () { }

		// Copy constructor

		public fixed_parameter (fixed_parameter p_fixed_parameter) : base (p_fixed_parameter.id, p_fixed_parameter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_parameter.appInfo;
			switch ((production_kind) p_fixed_parameter.kind)
			{
				case production_kind.g_fixed_parameter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_attributes_optional = (p_fixed_parameter.m_attributes_optional != null) ? new attributes_optional (p_fixed_parameter.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_parameter_modifier_optional = (p_fixed_parameter.m_parameter_modifier_optional != null) ? new parameter_modifier_optional (p_fixed_parameter.m_parameter_modifier_optional) : null) != null) m_parameter_modifier_optional.parent = this;
					if ((children [2] = m_type = (p_fixed_parameter.m_type != null) ? new type (p_fixed_parameter.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_identifier = (p_fixed_parameter.m_identifier != null) ? new identifier (p_fixed_parameter.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [4] = m_default_argument_optional = (p_fixed_parameter.m_default_argument_optional != null) ? new default_argument_optional (p_fixed_parameter.m_default_argument_optional) : null) != null) m_default_argument_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_parameter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_parameter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_parameter_modifier_optional?.Dispose ();
			m_type?.Dispose ();
			m_identifier?.Dispose ();
			m_default_argument_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-parameter

		// Content changing function(s) associated with production(s) of syntax rule fixed-parameter

		//
		// Content changing function associated with following production(s)
		// fixed-parameter -> attributes-optional parameter-modifier-optional type identifier default-argument-optional

		//

		public void change(attributes_optional p_attributes_optional, parameter_modifier_optional p_parameter_modifier_optional, type p_type, identifier p_identifier, default_argument_optional p_default_argument_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_parameter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_parameter_modifier_optional = p_parameter_modifier_optional;
			children [2] = m_type = p_type;
			children [3] = m_identifier = p_identifier;
			children [4] = m_default_argument_optional = p_default_argument_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-parameter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_parameter_modifier_optional != null) && m_parameter_modifier_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_default_argument_optional != null) && m_default_argument_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-parameter

		//
		// emit production tree node associated with any production of syntax rule fixed-parameter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_parameter_1:
					// emit syntax tree node associated with production
					// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_parameter_modifier_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_default_argument_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-parameter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_parameter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_parameter_1:
					// emit syntax tree node associated with production
					// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_parameter_modifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_default_argument_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-parameter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_parameter.production_kind kind = (fixed_parameter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_parameter.production_kind.g_fixed_parameter_1:
					// traverse syntax tree node associated with production
					// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

						m_attributes_optional.Visit (visitor, appData);
						m_parameter_modifier_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_default_argument_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_parameter_modifier_optional?.reparent (this);
			m_type?.reparent (this);
			m_identifier?.reparent (this);
			m_default_argument_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-parameter
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_parameter_modifier_optional = null;
			m_type = null;
			m_identifier = null;
			m_default_argument_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-parameter

		// counter of all nodes associated with syntax rule fixed-parameter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-parameter
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_parameter_modifier_optional")] public parameter_modifier_optional m_parameter_modifier_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_default_argument_optional")] public default_argument_optional m_default_argument_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-parameter

		// delegate function (callback) prototype associated with syntax rule fixed-parameter
		public delegate bool fixed_parameter_Callback (SyntaxTreeCallbackReason reason, fixed_parameter.production_kind kind, fixed_parameter p_fixed_parameter);

		// event associated with syntax rule fixed-parameter
		public event fixed_parameter_Callback fixed_parameter_Event;

		// event trigger associated with syntax rule fixed-parameter
		public bool Raise_fixed_parameter_Event (SyntaxTreeCallbackReason reason, fixed_parameter.production_kind kind, fixed_parameter p_fixed_parameter)
		{
			bool? status = fixed_parameter_Event?.Invoke (reason, kind, p_fixed_parameter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-parameter
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameter
		//

		public void Traverse (fixed_parameter p_fixed_parameter)
		{
			if (p_fixed_parameter.isLocked())
				return;
			p_fixed_parameter.dolock();
			fixed_parameter.production_kind kind = (fixed_parameter.production_kind) p_fixed_parameter.kind;
			p_fixed_parameter.turn_reset ();
			if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_parameter))
			switch (kind)
			{
				case fixed_parameter.production_kind.g_fixed_parameter_1:
					// traverse syntax tree node associated with production
					// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

					if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter))
						Traverse (p_fixed_parameter.m_attributes_optional);
					p_fixed_parameter.turn_inc ();
					if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter))
						Traverse (p_fixed_parameter.m_parameter_modifier_optional);
					p_fixed_parameter.turn_inc ();
					if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter))
						Traverse (p_fixed_parameter.m_type);
					p_fixed_parameter.turn_inc ();
					if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter))
						Traverse (p_fixed_parameter.m_identifier);
					p_fixed_parameter.turn_inc ();
					if (Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter))
						Traverse (p_fixed_parameter.m_default_argument_optional);
					p_fixed_parameter.turn_inc ();
					Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_parameter);
				break;
			}
			Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_parameter);
			p_fixed_parameter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameter
		//

		public void TraverseCommon (fixed_parameter p_fixed_parameter)
		{
			fixed_parameter.production_kind kind = (fixed_parameter.production_kind) p_fixed_parameter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_parameter))
			switch (kind)
			{
				case fixed_parameter.production_kind.g_fixed_parameter_1:
					// traverse syntax tree node associated with production
					// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

						TraverseCommon (p_fixed_parameter.m_attributes_optional);
						TraverseCommon (p_fixed_parameter.m_parameter_modifier_optional);
						TraverseCommon (p_fixed_parameter.m_type);
						TraverseCommon (p_fixed_parameter.m_identifier);
						TraverseCommon (p_fixed_parameter.m_default_argument_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_parameter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-parameter

		//
		// create syntax tree node associated with production
		// fixed-parameter: attributes-optional parameter-modifier-optional type identifier default-argument-optional

		//

		public fixed_parameter fixed_parameter_1 (attributes_optional p_attributes_optional, parameter_modifier_optional p_parameter_modifier_optional, type p_type, identifier p_identifier, default_argument_optional p_default_argument_optional)
		{
			fixed_parameter p_fixed_parameter_ref = new fixed_parameter(p_attributes_optional, p_parameter_modifier_optional, p_type, p_identifier, p_default_argument_optional);
			p_attributes_optional.parent = p_fixed_parameter_ref;
			p_parameter_modifier_optional.parent = p_fixed_parameter_ref;
			p_type.parent = p_fixed_parameter_ref;
			p_identifier.parent = p_fixed_parameter_ref;
			p_default_argument_optional.parent = p_fixed_parameter_ref;
			Raise_fixed_parameter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_parameter.production_kind.g_fixed_parameter_1, p_fixed_parameter_ref);
			return p_fixed_parameter_ref;
		}
		#endregion
	};
}
