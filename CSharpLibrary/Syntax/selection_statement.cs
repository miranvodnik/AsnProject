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
	// class associated with syntax rule selection-statement
	//

	[DataContract]
	public class	selection_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule selection-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule selection-statement
		{
			g_selection_statement_1 = 1,	// if-statement

			g_selection_statement_2 = 2,	// switch-statement

		};
		#endregion
		#region production markers associated with the syntax rule selection-statement

		// markers associated with production: selection-statement -> if-statement

		public enum production_marker_1 : ushort
		{
			m_if_statement,
			final
		};

		// markers associated with production: selection-statement -> switch-statement

		public enum production_marker_2 : ushort
		{
			m_switch_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule selection-statement

		// Constructor declaration(s) associated with production(s) of syntax rule selection-statement

		//
		// Constructor associated with the following production(s)
		// selection-statement -> if-statement

		//

		public selection_statement (if_statement p_if_statement) : base ((uint) ProductionID._selection_statement_ID, (uint) production_kind.g_selection_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_if_statement = p_if_statement;
		}

		//
		// Constructor associated with the following production(s)
		// selection-statement -> switch-statement

		//

		public selection_statement (switch_statement p_switch_statement) : base ((uint) ProductionID._selection_statement_ID, (uint) production_kind.g_selection_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_switch_statement = p_switch_statement;
		}

		public selection_statement () { }

		// Copy constructor

		public selection_statement (selection_statement p_selection_statement) : base (p_selection_statement.id, p_selection_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_selection_statement.appInfo;
			switch ((production_kind) p_selection_statement.kind)
			{
				case production_kind.g_selection_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_if_statement = (p_selection_statement.m_if_statement != null) ? new if_statement (p_selection_statement.m_if_statement) : null) != null) m_if_statement.parent = this;
					break;
				case production_kind.g_selection_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_switch_statement = (p_selection_statement.m_switch_statement != null) ? new switch_statement (p_selection_statement.m_switch_statement) : null) != null) m_switch_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "selection_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new selection_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_if_statement?.Dispose ();
			m_switch_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule selection-statement

		// Content changing function(s) associated with production(s) of syntax rule selection-statement

		//
		// Content changing function associated with following production(s)
		// selection-statement -> if-statement

		//

		public void change(if_statement p_if_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_selection_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_if_statement = p_if_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// selection-statement -> switch-statement

		//

		public void change(switch_statement p_switch_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_selection_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_switch_statement = p_switch_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule selection-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_if_statement != null) && m_if_statement.checkInclusion (element) ||
				(m_switch_statement != null) && m_switch_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule selection-statement

		//
		// emit production tree node associated with any production of syntax rule selection-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_selection_statement_1:
					// emit syntax tree node associated with production
					// selection-statement: if-statement

					s += m_if_statement.Emit (depth - 1);
				break;
				case production_kind.g_selection_statement_2:
					// emit syntax tree node associated with production
					// selection-statement: switch-statement

					s += m_switch_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule selection-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "selection_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_selection_statement_1:
					// emit syntax tree node associated with production
					// selection-statement: if-statement

					s += m_if_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_selection_statement_2:
					// emit syntax tree node associated with production
					// selection-statement: switch-statement

					s += m_switch_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule selection-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule selection-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			selection_statement.production_kind kind = (selection_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case selection_statement.production_kind.g_selection_statement_1:
					// traverse syntax tree node associated with production
					// selection-statement: if-statement

						m_if_statement.Visit (visitor, appData);
				break;
				case selection_statement.production_kind.g_selection_statement_2:
					// traverse syntax tree node associated with production
					// selection-statement: switch-statement

						m_switch_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_if_statement?.reparent (this);
			m_switch_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule selection-statement
		//

		public void _init ()
		{
			m_if_statement = null;
			m_switch_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule selection-statement

		// counter of all nodes associated with syntax rule selection-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule selection-statement
		[DataMember (Name = "m_if_statement")] public if_statement m_if_statement { get; private set; }
		[DataMember (Name = "m_switch_statement")] public switch_statement m_switch_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule selection-statement

		// delegate function (callback) prototype associated with syntax rule selection-statement
		public delegate bool selection_statement_Callback (SyntaxTreeCallbackReason reason, selection_statement.production_kind kind, selection_statement p_selection_statement);

		// event associated with syntax rule selection-statement
		public event selection_statement_Callback selection_statement_Event;

		// event trigger associated with syntax rule selection-statement
		public bool Raise_selection_statement_Event (SyntaxTreeCallbackReason reason, selection_statement.production_kind kind, selection_statement p_selection_statement)
		{
			bool? status = selection_statement_Event?.Invoke (reason, kind, p_selection_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule selection-statement
		//
		// traverse syntax tree node associated with any production of syntax rule selection-statement
		//

		public void Traverse (selection_statement p_selection_statement)
		{
			if (p_selection_statement.isLocked())
				return;
			p_selection_statement.dolock();
			selection_statement.production_kind kind = (selection_statement.production_kind) p_selection_statement.kind;
			p_selection_statement.turn_reset ();
			if (Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_selection_statement))
			switch (kind)
			{
				case selection_statement.production_kind.g_selection_statement_1:
					// traverse syntax tree node associated with production
					// selection-statement: if-statement

					if (Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_selection_statement))
						Traverse (p_selection_statement.m_if_statement);
					p_selection_statement.turn_inc ();
					Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_selection_statement);
				break;
				case selection_statement.production_kind.g_selection_statement_2:
					// traverse syntax tree node associated with production
					// selection-statement: switch-statement

					if (Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_selection_statement))
						Traverse (p_selection_statement.m_switch_statement);
					p_selection_statement.turn_inc ();
					Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_selection_statement);
				break;
			}
			Raise_selection_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_selection_statement);
			p_selection_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule selection-statement
		//

		public void TraverseCommon (selection_statement p_selection_statement)
		{
			selection_statement.production_kind kind = (selection_statement.production_kind) p_selection_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_selection_statement))
			switch (kind)
			{
				case selection_statement.production_kind.g_selection_statement_1:
					// traverse syntax tree node associated with production
					// selection-statement: if-statement

						TraverseCommon (p_selection_statement.m_if_statement);
				break;
				case selection_statement.production_kind.g_selection_statement_2:
					// traverse syntax tree node associated with production
					// selection-statement: switch-statement

						TraverseCommon (p_selection_statement.m_switch_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_selection_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule selection-statement

		//
		// create syntax tree node associated with production
		// selection-statement: if-statement

		//

		public selection_statement selection_statement_1 (if_statement p_if_statement)
		{
			selection_statement p_selection_statement_ref = new selection_statement(p_if_statement);
			p_if_statement.parent = p_selection_statement_ref;
			Raise_selection_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, selection_statement.production_kind.g_selection_statement_1, p_selection_statement_ref);
			return p_selection_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// selection-statement: switch-statement

		//

		public selection_statement selection_statement_2 (switch_statement p_switch_statement)
		{
			selection_statement p_selection_statement_ref = new selection_statement(p_switch_statement);
			p_switch_statement.parent = p_selection_statement_ref;
			Raise_selection_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, selection_statement.production_kind.g_selection_statement_2, p_selection_statement_ref);
			return p_selection_statement_ref;
		}
		#endregion
	};
}
