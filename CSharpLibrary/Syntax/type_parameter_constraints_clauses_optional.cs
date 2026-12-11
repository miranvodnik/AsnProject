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
	// class associated with syntax rule type-parameter-constraints-clauses-optional
	//

	[DataContract]
	public class	type_parameter_constraints_clauses_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameter-constraints-clauses-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameter-constraints-clauses-optional
		{
			g_type_parameter_constraints_clauses_optional_1 = 1,	// %empty

			g_type_parameter_constraints_clauses_optional_2 = 2,	// type-parameter-constraints-clauses

		};
		#endregion
		#region production markers associated with the syntax rule type-parameter-constraints-clauses-optional

		// markers associated with production: type-parameter-constraints-clauses-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: type-parameter-constraints-clauses-optional -> type-parameter-constraints-clauses

		public enum production_marker_2 : ushort
		{
			m_type_parameter_constraints_clauses,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameter-constraints-clauses-optional

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameter-constraints-clauses-optional

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints-clauses-optional -> %empty

		//

		public type_parameter_constraints_clauses_optional () : base ((uint) ProductionID._type_parameter_constraints_clauses_optional_ID, (uint) production_kind.g_type_parameter_constraints_clauses_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints-clauses-optional -> type-parameter-constraints-clauses

		//

		public type_parameter_constraints_clauses_optional (type_parameter_constraints_clauses p_type_parameter_constraints_clauses) : base ((uint) ProductionID._type_parameter_constraints_clauses_optional_ID, (uint) production_kind.g_type_parameter_constraints_clauses_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameter_constraints_clauses = p_type_parameter_constraints_clauses;
		}

		// Copy constructor

		public type_parameter_constraints_clauses_optional (type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional) : base (p_type_parameter_constraints_clauses_optional.id, p_type_parameter_constraints_clauses_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameter_constraints_clauses_optional.appInfo;
			switch ((production_kind) p_type_parameter_constraints_clauses_optional.kind)
			{
				case production_kind.g_type_parameter_constraints_clauses_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_type_parameter_constraints_clauses_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameter_constraints_clauses = (p_type_parameter_constraints_clauses_optional.m_type_parameter_constraints_clauses != null) ? new type_parameter_constraints_clauses (p_type_parameter_constraints_clauses_optional.m_type_parameter_constraints_clauses) : null) != null) m_type_parameter_constraints_clauses.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameter_constraints_clauses_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameter_constraints_clauses_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_parameter_constraints_clauses?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameter-constraints-clauses-optional

		// Content changing function(s) associated with production(s) of syntax rule type-parameter-constraints-clauses-optional

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints-clauses-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_clauses_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints-clauses-optional -> type-parameter-constraints-clauses

		//

		public void change(type_parameter_constraints_clauses p_type_parameter_constraints_clauses)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_clauses_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameter_constraints_clauses = p_type_parameter_constraints_clauses;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameter-constraints-clauses-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_parameter_constraints_clauses != null) && m_type_parameter_constraints_clauses.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameter-constraints-clauses-optional

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clauses-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_parameter_constraints_clauses_optional_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: %empty

				break;
				case production_kind.g_type_parameter_constraints_clauses_optional_2:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

					s += m_type_parameter_constraints_clauses.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clauses-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_parameter_constraints_clauses_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_parameter_constraints_clauses_optional_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: %empty

				break;
				case production_kind.g_type_parameter_constraints_clauses_optional_2:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

					s += m_type_parameter_constraints_clauses.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameter-constraints-clauses-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_parameter_constraints_clauses_optional.production_kind kind = (type_parameter_constraints_clauses_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: %empty

				break;
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

						m_type_parameter_constraints_clauses.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_parameter_constraints_clauses?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-parameter-constraints-clauses-optional
		//

		public void _init ()
		{
			m_type_parameter_constraints_clauses = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameter-constraints-clauses-optional

		// counter of all nodes associated with syntax rule type-parameter-constraints-clauses-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameter-constraints-clauses-optional
		[DataMember (Name = "m_type_parameter_constraints_clauses")] public type_parameter_constraints_clauses m_type_parameter_constraints_clauses { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameter-constraints-clauses-optional

		// delegate function (callback) prototype associated with syntax rule type-parameter-constraints-clauses-optional
		public delegate bool type_parameter_constraints_clauses_optional_Callback (SyntaxTreeCallbackReason reason, type_parameter_constraints_clauses_optional.production_kind kind, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional);

		// event associated with syntax rule type-parameter-constraints-clauses-optional
		public event type_parameter_constraints_clauses_optional_Callback type_parameter_constraints_clauses_optional_Event;

		// event trigger associated with syntax rule type-parameter-constraints-clauses-optional
		public bool Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason reason, type_parameter_constraints_clauses_optional.production_kind kind, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			bool? status = type_parameter_constraints_clauses_optional_Event?.Invoke (reason, kind, p_type_parameter_constraints_clauses_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameter-constraints-clauses-optional
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses-optional
		//

		public void Traverse (type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			if (p_type_parameter_constraints_clauses_optional.isLocked())
				return;
			p_type_parameter_constraints_clauses_optional.dolock();
			type_parameter_constraints_clauses_optional.production_kind kind = (type_parameter_constraints_clauses_optional.production_kind) p_type_parameter_constraints_clauses_optional.kind;
			p_type_parameter_constraints_clauses_optional.turn_reset ();
			if (Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_parameter_constraints_clauses_optional))
			switch (kind)
			{
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: %empty

				break;
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

					if (Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints_clauses_optional))
						Traverse (p_type_parameter_constraints_clauses_optional.m_type_parameter_constraints_clauses);
					p_type_parameter_constraints_clauses_optional.turn_inc ();
					Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints_clauses_optional);
				break;
			}
			Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_parameter_constraints_clauses_optional);
			p_type_parameter_constraints_clauses_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clauses-optional
		//

		public void TraverseCommon (type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			type_parameter_constraints_clauses_optional.production_kind kind = (type_parameter_constraints_clauses_optional.production_kind) p_type_parameter_constraints_clauses_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_parameter_constraints_clauses_optional))
			switch (kind)
			{
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: %empty

				break;
				case type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

						TraverseCommon (p_type_parameter_constraints_clauses_optional.m_type_parameter_constraints_clauses);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_parameter_constraints_clauses_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameter-constraints-clauses-optional

		//
		// create syntax tree node associated with production
		// type-parameter-constraints-clauses-optional: %empty

		//

		public type_parameter_constraints_clauses_optional type_parameter_constraints_clauses_optional_1 ()
		{
			type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional_ref = new type_parameter_constraints_clauses_optional();
			Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_1, p_type_parameter_constraints_clauses_optional_ref);
			return p_type_parameter_constraints_clauses_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints-clauses-optional: type-parameter-constraints-clauses

		//

		public type_parameter_constraints_clauses_optional type_parameter_constraints_clauses_optional_2 (type_parameter_constraints_clauses p_type_parameter_constraints_clauses)
		{
			type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional_ref = new type_parameter_constraints_clauses_optional(p_type_parameter_constraints_clauses);
			p_type_parameter_constraints_clauses.parent = p_type_parameter_constraints_clauses_optional_ref;
			Raise_type_parameter_constraints_clauses_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints_clauses_optional.production_kind.g_type_parameter_constraints_clauses_optional_2, p_type_parameter_constraints_clauses_optional_ref);
			return p_type_parameter_constraints_clauses_optional_ref;
		}
		#endregion
	};
}
