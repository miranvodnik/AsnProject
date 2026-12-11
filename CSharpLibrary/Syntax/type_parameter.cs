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
	// class associated with syntax rule type-parameter
	//

	[DataContract]
	public class	type_parameter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameter
		{
			g_type_parameter_1 = 1,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule type-parameter

		// markers associated with production: type-parameter -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameter

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameter

		//
		// Constructor associated with the following production(s)
		// type-parameter -> identifier

		//

		public type_parameter (identifier p_identifier) : base ((uint) ProductionID._type_parameter_ID, (uint) production_kind.g_type_parameter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public type_parameter () { }

		// Copy constructor

		public type_parameter (type_parameter p_type_parameter) : base (p_type_parameter.id, p_type_parameter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameter.appInfo;
			switch ((production_kind) p_type_parameter.kind)
			{
				case production_kind.g_type_parameter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_type_parameter.m_identifier != null) ? new identifier (p_type_parameter.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameter

		// Content changing function(s) associated with production(s) of syntax rule type-parameter

		//
		// Content changing function associated with following production(s)
		// type-parameter -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameter

		//
		// emit production tree node associated with any production of syntax rule type-parameter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_parameter_1:
					// emit syntax tree node associated with production
					// type-parameter: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_parameter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_parameter_1:
					// emit syntax tree node associated with production
					// type-parameter: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_parameter.production_kind kind = (type_parameter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_parameter.production_kind.g_type_parameter_1:
					// traverse syntax tree node associated with production
					// type-parameter: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-parameter
		//

		public void _init ()
		{
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameter

		// counter of all nodes associated with syntax rule type-parameter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameter
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameter

		// delegate function (callback) prototype associated with syntax rule type-parameter
		public delegate bool type_parameter_Callback (SyntaxTreeCallbackReason reason, type_parameter.production_kind kind, type_parameter p_type_parameter);

		// event associated with syntax rule type-parameter
		public event type_parameter_Callback type_parameter_Event;

		// event trigger associated with syntax rule type-parameter
		public bool Raise_type_parameter_Event (SyntaxTreeCallbackReason reason, type_parameter.production_kind kind, type_parameter p_type_parameter)
		{
			bool? status = type_parameter_Event?.Invoke (reason, kind, p_type_parameter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameter
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter
		//

		public void Traverse (type_parameter p_type_parameter)
		{
			if (p_type_parameter.isLocked())
				return;
			p_type_parameter.dolock();
			type_parameter.production_kind kind = (type_parameter.production_kind) p_type_parameter.kind;
			p_type_parameter.turn_reset ();
			if (Raise_type_parameter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_parameter))
			switch (kind)
			{
				case type_parameter.production_kind.g_type_parameter_1:
					// traverse syntax tree node associated with production
					// type-parameter: identifier

					if (Raise_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter))
						Traverse (p_type_parameter.m_identifier);
					p_type_parameter.turn_inc ();
					Raise_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter);
				break;
			}
			Raise_type_parameter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_parameter);
			p_type_parameter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter
		//

		public void TraverseCommon (type_parameter p_type_parameter)
		{
			type_parameter.production_kind kind = (type_parameter.production_kind) p_type_parameter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_parameter))
			switch (kind)
			{
				case type_parameter.production_kind.g_type_parameter_1:
					// traverse syntax tree node associated with production
					// type-parameter: identifier

						TraverseCommon (p_type_parameter.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_parameter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameter

		//
		// create syntax tree node associated with production
		// type-parameter: identifier

		//

		public type_parameter type_parameter_1 (identifier p_identifier)
		{
			type_parameter p_type_parameter_ref = new type_parameter(p_identifier);
			p_identifier.parent = p_type_parameter_ref;
			Raise_type_parameter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter.production_kind.g_type_parameter_1, p_type_parameter_ref);
			return p_type_parameter_ref;
		}
		#endregion
	};
}
