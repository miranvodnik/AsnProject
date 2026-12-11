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
	// class associated with syntax rule select-or-group-clause
	//

	[DataContract]
	public class	select_or_group_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule select-or-group-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule select-or-group-clause
		{
			g_select_or_group_clause_1 = 1,	// select-clause

			g_select_or_group_clause_2 = 2,	// group-clause

		};
		#endregion
		#region production markers associated with the syntax rule select-or-group-clause

		// markers associated with production: select-or-group-clause -> select-clause

		public enum production_marker_1 : ushort
		{
			m_select_clause,
			final
		};

		// markers associated with production: select-or-group-clause -> group-clause

		public enum production_marker_2 : ushort
		{
			m_group_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule select-or-group-clause

		// Constructor declaration(s) associated with production(s) of syntax rule select-or-group-clause

		//
		// Constructor associated with the following production(s)
		// select-or-group-clause -> select-clause

		//

		public select_or_group_clause (select_clause p_select_clause) : base ((uint) ProductionID._select_or_group_clause_ID, (uint) production_kind.g_select_or_group_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_select_clause = p_select_clause;
		}

		//
		// Constructor associated with the following production(s)
		// select-or-group-clause -> group-clause

		//

		public select_or_group_clause (group_clause p_group_clause) : base ((uint) ProductionID._select_or_group_clause_ID, (uint) production_kind.g_select_or_group_clause_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_group_clause = p_group_clause;
		}

		public select_or_group_clause () { }

		// Copy constructor

		public select_or_group_clause (select_or_group_clause p_select_or_group_clause) : base (p_select_or_group_clause.id, p_select_or_group_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_select_or_group_clause.appInfo;
			switch ((production_kind) p_select_or_group_clause.kind)
			{
				case production_kind.g_select_or_group_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_select_clause = (p_select_or_group_clause.m_select_clause != null) ? new select_clause (p_select_or_group_clause.m_select_clause) : null) != null) m_select_clause.parent = this;
					break;
				case production_kind.g_select_or_group_clause_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_group_clause = (p_select_or_group_clause.m_group_clause != null) ? new group_clause (p_select_or_group_clause.m_group_clause) : null) != null) m_group_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "select_or_group_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new select_or_group_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_select_clause?.Dispose ();
			m_group_clause?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule select-or-group-clause

		// Content changing function(s) associated with production(s) of syntax rule select-or-group-clause

		//
		// Content changing function associated with following production(s)
		// select-or-group-clause -> select-clause

		//

		public void change(select_clause p_select_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_select_or_group_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_select_clause = p_select_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// select-or-group-clause -> group-clause

		//

		public void change(group_clause p_group_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_select_or_group_clause_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_group_clause = p_group_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule select-or-group-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_select_clause != null) && m_select_clause.checkInclusion (element) ||
				(m_group_clause != null) && m_group_clause.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule select-or-group-clause

		//
		// emit production tree node associated with any production of syntax rule select-or-group-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_select_or_group_clause_1:
					// emit syntax tree node associated with production
					// select-or-group-clause: select-clause

					s += m_select_clause.Emit (depth - 1);
				break;
				case production_kind.g_select_or_group_clause_2:
					// emit syntax tree node associated with production
					// select-or-group-clause: group-clause

					s += m_group_clause.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule select-or-group-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "select_or_group_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_select_or_group_clause_1:
					// emit syntax tree node associated with production
					// select-or-group-clause: select-clause

					s += m_select_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_select_or_group_clause_2:
					// emit syntax tree node associated with production
					// select-or-group-clause: group-clause

					s += m_group_clause.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule select-or-group-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule select-or-group-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			select_or_group_clause.production_kind kind = (select_or_group_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case select_or_group_clause.production_kind.g_select_or_group_clause_1:
					// traverse syntax tree node associated with production
					// select-or-group-clause: select-clause

						m_select_clause.Visit (visitor, appData);
				break;
				case select_or_group_clause.production_kind.g_select_or_group_clause_2:
					// traverse syntax tree node associated with production
					// select-or-group-clause: group-clause

						m_group_clause.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_select_clause?.reparent (this);
			m_group_clause?.reparent (this);
		}

		//
		// initialize object associated with syntax rule select-or-group-clause
		//

		public void _init ()
		{
			m_select_clause = null;
			m_group_clause = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule select-or-group-clause

		// counter of all nodes associated with syntax rule select-or-group-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule select-or-group-clause
		[DataMember (Name = "m_select_clause")] public select_clause m_select_clause { get; private set; }
		[DataMember (Name = "m_group_clause")] public group_clause m_group_clause { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule select-or-group-clause

		// delegate function (callback) prototype associated with syntax rule select-or-group-clause
		public delegate bool select_or_group_clause_Callback (SyntaxTreeCallbackReason reason, select_or_group_clause.production_kind kind, select_or_group_clause p_select_or_group_clause);

		// event associated with syntax rule select-or-group-clause
		public event select_or_group_clause_Callback select_or_group_clause_Event;

		// event trigger associated with syntax rule select-or-group-clause
		public bool Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason reason, select_or_group_clause.production_kind kind, select_or_group_clause p_select_or_group_clause)
		{
			bool? status = select_or_group_clause_Event?.Invoke (reason, kind, p_select_or_group_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule select-or-group-clause
		//
		// traverse syntax tree node associated with any production of syntax rule select-or-group-clause
		//

		public void Traverse (select_or_group_clause p_select_or_group_clause)
		{
			if (p_select_or_group_clause.isLocked())
				return;
			p_select_or_group_clause.dolock();
			select_or_group_clause.production_kind kind = (select_or_group_clause.production_kind) p_select_or_group_clause.kind;
			p_select_or_group_clause.turn_reset ();
			if (Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_select_or_group_clause))
			switch (kind)
			{
				case select_or_group_clause.production_kind.g_select_or_group_clause_1:
					// traverse syntax tree node associated with production
					// select-or-group-clause: select-clause

					if (Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_or_group_clause))
						Traverse (p_select_or_group_clause.m_select_clause);
					p_select_or_group_clause.turn_inc ();
					Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_or_group_clause);
				break;
				case select_or_group_clause.production_kind.g_select_or_group_clause_2:
					// traverse syntax tree node associated with production
					// select-or-group-clause: group-clause

					if (Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_or_group_clause))
						Traverse (p_select_or_group_clause.m_group_clause);
					p_select_or_group_clause.turn_inc ();
					Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_or_group_clause);
				break;
			}
			Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_select_or_group_clause);
			p_select_or_group_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule select-or-group-clause
		//

		public void TraverseCommon (select_or_group_clause p_select_or_group_clause)
		{
			select_or_group_clause.production_kind kind = (select_or_group_clause.production_kind) p_select_or_group_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_select_or_group_clause))
			switch (kind)
			{
				case select_or_group_clause.production_kind.g_select_or_group_clause_1:
					// traverse syntax tree node associated with production
					// select-or-group-clause: select-clause

						TraverseCommon (p_select_or_group_clause.m_select_clause);
				break;
				case select_or_group_clause.production_kind.g_select_or_group_clause_2:
					// traverse syntax tree node associated with production
					// select-or-group-clause: group-clause

						TraverseCommon (p_select_or_group_clause.m_group_clause);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_select_or_group_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule select-or-group-clause

		//
		// create syntax tree node associated with production
		// select-or-group-clause: select-clause

		//

		public select_or_group_clause select_or_group_clause_1 (select_clause p_select_clause)
		{
			select_or_group_clause p_select_or_group_clause_ref = new select_or_group_clause(p_select_clause);
			p_select_clause.parent = p_select_or_group_clause_ref;
			Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, select_or_group_clause.production_kind.g_select_or_group_clause_1, p_select_or_group_clause_ref);
			return p_select_or_group_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// select-or-group-clause: group-clause

		//

		public select_or_group_clause select_or_group_clause_2 (group_clause p_group_clause)
		{
			select_or_group_clause p_select_or_group_clause_ref = new select_or_group_clause(p_group_clause);
			p_group_clause.parent = p_select_or_group_clause_ref;
			Raise_select_or_group_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, select_or_group_clause.production_kind.g_select_or_group_clause_2, p_select_or_group_clause_ref);
			return p_select_or_group_clause_ref;
		}
		#endregion
	};
}
