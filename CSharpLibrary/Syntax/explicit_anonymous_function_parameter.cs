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
	// class associated with syntax rule explicit-anonymous-function-parameter
	//

	[DataContract]
	public class	explicit_anonymous_function_parameter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule explicit-anonymous-function-parameter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule explicit-anonymous-function-parameter
		{
			g_explicit_anonymous_function_parameter_1 = 1,	// anonymous-function-parameter-modifier-optional type identifier

		};
		#endregion
		#region production markers associated with the syntax rule explicit-anonymous-function-parameter

		// markers associated with production: explicit-anonymous-function-parameter -> anonymous-function-parameter-modifier-optional type identifier

		public enum production_marker_1 : ushort
		{
			m_anonymous_function_parameter_modifier_optional,
			m_type,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule explicit-anonymous-function-parameter

		// Constructor declaration(s) associated with production(s) of syntax rule explicit-anonymous-function-parameter

		//
		// Constructor associated with the following production(s)
		// explicit-anonymous-function-parameter -> anonymous-function-parameter-modifier-optional type identifier

		//

		public explicit_anonymous_function_parameter (anonymous_function_parameter_modifier_optional p_anonymous_function_parameter_modifier_optional, type p_type, identifier p_identifier) : base ((uint) ProductionID._explicit_anonymous_function_parameter_ID, (uint) production_kind.g_explicit_anonymous_function_parameter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_anonymous_function_parameter_modifier_optional = p_anonymous_function_parameter_modifier_optional;
			children[1] = m_type = p_type;
			children[2] = m_identifier = p_identifier;
		}

		public explicit_anonymous_function_parameter () { }

		// Copy constructor

		public explicit_anonymous_function_parameter (explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter) : base (p_explicit_anonymous_function_parameter.id, p_explicit_anonymous_function_parameter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_explicit_anonymous_function_parameter.appInfo;
			switch ((production_kind) p_explicit_anonymous_function_parameter.kind)
			{
				case production_kind.g_explicit_anonymous_function_parameter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_anonymous_function_parameter_modifier_optional = (p_explicit_anonymous_function_parameter.m_anonymous_function_parameter_modifier_optional != null) ? new anonymous_function_parameter_modifier_optional (p_explicit_anonymous_function_parameter.m_anonymous_function_parameter_modifier_optional) : null) != null) m_anonymous_function_parameter_modifier_optional.parent = this;
					if ((children [1] = m_type = (p_explicit_anonymous_function_parameter.m_type != null) ? new type (p_explicit_anonymous_function_parameter.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_identifier = (p_explicit_anonymous_function_parameter.m_identifier != null) ? new identifier (p_explicit_anonymous_function_parameter.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "explicit_anonymous_function_parameter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new explicit_anonymous_function_parameter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_anonymous_function_parameter_modifier_optional?.Dispose ();
			m_type?.Dispose ();
			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule explicit-anonymous-function-parameter

		// Content changing function(s) associated with production(s) of syntax rule explicit-anonymous-function-parameter

		//
		// Content changing function associated with following production(s)
		// explicit-anonymous-function-parameter -> anonymous-function-parameter-modifier-optional type identifier

		//

		public void change(anonymous_function_parameter_modifier_optional p_anonymous_function_parameter_modifier_optional, type p_type, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_explicit_anonymous_function_parameter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_anonymous_function_parameter_modifier_optional = p_anonymous_function_parameter_modifier_optional;
			children [1] = m_type = p_type;
			children [2] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule explicit-anonymous-function-parameter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_anonymous_function_parameter_modifier_optional != null) && m_anonymous_function_parameter_modifier_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule explicit-anonymous-function-parameter

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-parameter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_explicit_anonymous_function_parameter_1:
					// emit syntax tree node associated with production
					// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

					s += m_anonymous_function_parameter_modifier_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-parameter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "explicit_anonymous_function_parameter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_explicit_anonymous_function_parameter_1:
					// emit syntax tree node associated with production
					// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

					s += m_anonymous_function_parameter_modifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule explicit-anonymous-function-parameter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			explicit_anonymous_function_parameter.production_kind kind = (explicit_anonymous_function_parameter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case explicit_anonymous_function_parameter.production_kind.g_explicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

						m_anonymous_function_parameter_modifier_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_anonymous_function_parameter_modifier_optional?.reparent (this);
			m_type?.reparent (this);
			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule explicit-anonymous-function-parameter
		//

		public void _init ()
		{
			m_anonymous_function_parameter_modifier_optional = null;
			m_type = null;
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule explicit-anonymous-function-parameter

		// counter of all nodes associated with syntax rule explicit-anonymous-function-parameter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule explicit-anonymous-function-parameter
		[DataMember (Name = "m_anonymous_function_parameter_modifier_optional")] public anonymous_function_parameter_modifier_optional m_anonymous_function_parameter_modifier_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule explicit-anonymous-function-parameter

		// delegate function (callback) prototype associated with syntax rule explicit-anonymous-function-parameter
		public delegate bool explicit_anonymous_function_parameter_Callback (SyntaxTreeCallbackReason reason, explicit_anonymous_function_parameter.production_kind kind, explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter);

		// event associated with syntax rule explicit-anonymous-function-parameter
		public event explicit_anonymous_function_parameter_Callback explicit_anonymous_function_parameter_Event;

		// event trigger associated with syntax rule explicit-anonymous-function-parameter
		public bool Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason reason, explicit_anonymous_function_parameter.production_kind kind, explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			bool? status = explicit_anonymous_function_parameter_Event?.Invoke (reason, kind, p_explicit_anonymous_function_parameter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule explicit-anonymous-function-parameter
		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter
		//

		public void Traverse (explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			if (p_explicit_anonymous_function_parameter.isLocked())
				return;
			p_explicit_anonymous_function_parameter.dolock();
			explicit_anonymous_function_parameter.production_kind kind = (explicit_anonymous_function_parameter.production_kind) p_explicit_anonymous_function_parameter.kind;
			p_explicit_anonymous_function_parameter.turn_reset ();
			if (Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_explicit_anonymous_function_parameter))
			switch (kind)
			{
				case explicit_anonymous_function_parameter.production_kind.g_explicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

					if (Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_parameter))
						Traverse (p_explicit_anonymous_function_parameter.m_anonymous_function_parameter_modifier_optional);
					p_explicit_anonymous_function_parameter.turn_inc ();
					if (Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_parameter))
						Traverse (p_explicit_anonymous_function_parameter.m_type);
					p_explicit_anonymous_function_parameter.turn_inc ();
					if (Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_parameter))
						Traverse (p_explicit_anonymous_function_parameter.m_identifier);
					p_explicit_anonymous_function_parameter.turn_inc ();
					Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_parameter);
				break;
			}
			Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_explicit_anonymous_function_parameter);
			p_explicit_anonymous_function_parameter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-parameter
		//

		public void TraverseCommon (explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter)
		{
			explicit_anonymous_function_parameter.production_kind kind = (explicit_anonymous_function_parameter.production_kind) p_explicit_anonymous_function_parameter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_explicit_anonymous_function_parameter))
			switch (kind)
			{
				case explicit_anonymous_function_parameter.production_kind.g_explicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

						TraverseCommon (p_explicit_anonymous_function_parameter.m_anonymous_function_parameter_modifier_optional);
						TraverseCommon (p_explicit_anonymous_function_parameter.m_type);
						TraverseCommon (p_explicit_anonymous_function_parameter.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_explicit_anonymous_function_parameter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule explicit-anonymous-function-parameter

		//
		// create syntax tree node associated with production
		// explicit-anonymous-function-parameter: anonymous-function-parameter-modifier-optional type identifier

		//

		public explicit_anonymous_function_parameter explicit_anonymous_function_parameter_1 (anonymous_function_parameter_modifier_optional p_anonymous_function_parameter_modifier_optional, type p_type, identifier p_identifier)
		{
			explicit_anonymous_function_parameter p_explicit_anonymous_function_parameter_ref = new explicit_anonymous_function_parameter(p_anonymous_function_parameter_modifier_optional, p_type, p_identifier);
			p_anonymous_function_parameter_modifier_optional.parent = p_explicit_anonymous_function_parameter_ref;
			p_type.parent = p_explicit_anonymous_function_parameter_ref;
			p_identifier.parent = p_explicit_anonymous_function_parameter_ref;
			Raise_explicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, explicit_anonymous_function_parameter.production_kind.g_explicit_anonymous_function_parameter_1, p_explicit_anonymous_function_parameter_ref);
			return p_explicit_anonymous_function_parameter_ref;
		}
		#endregion
	};
}
