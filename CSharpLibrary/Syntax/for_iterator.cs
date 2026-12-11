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
	// class associated with syntax rule for-iterator
	//

	[DataContract]
	public class	for_iterator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule for-iterator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule for-iterator
		{
			g_for_iterator_1 = 1,	// statement-expression-list

		};
		#endregion
		#region production markers associated with the syntax rule for-iterator

		// markers associated with production: for-iterator -> statement-expression-list

		public enum production_marker_1 : ushort
		{
			m_statement_expression_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule for-iterator

		// Constructor declaration(s) associated with production(s) of syntax rule for-iterator

		//
		// Constructor associated with the following production(s)
		// for-iterator -> statement-expression-list

		//

		public for_iterator (statement_expression_list p_statement_expression_list) : base ((uint) ProductionID._for_iterator_ID, (uint) production_kind.g_for_iterator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_statement_expression_list = p_statement_expression_list;
		}

		public for_iterator () { }

		// Copy constructor

		public for_iterator (for_iterator p_for_iterator) : base (p_for_iterator.id, p_for_iterator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_for_iterator.appInfo;
			switch ((production_kind) p_for_iterator.kind)
			{
				case production_kind.g_for_iterator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_statement_expression_list = (p_for_iterator.m_statement_expression_list != null) ? new statement_expression_list (p_for_iterator.m_statement_expression_list) : null) != null) m_statement_expression_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "for_iterator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new for_iterator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_statement_expression_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule for-iterator

		// Content changing function(s) associated with production(s) of syntax rule for-iterator

		//
		// Content changing function associated with following production(s)
		// for-iterator -> statement-expression-list

		//

		public void change(statement_expression_list p_statement_expression_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_iterator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_statement_expression_list = p_statement_expression_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule for-iterator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_statement_expression_list != null) && m_statement_expression_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule for-iterator

		//
		// emit production tree node associated with any production of syntax rule for-iterator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_for_iterator_1:
					// emit syntax tree node associated with production
					// for-iterator: statement-expression-list

					s += m_statement_expression_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule for-iterator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "for_iterator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_for_iterator_1:
					// emit syntax tree node associated with production
					// for-iterator: statement-expression-list

					s += m_statement_expression_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule for-iterator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			for_iterator.production_kind kind = (for_iterator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case for_iterator.production_kind.g_for_iterator_1:
					// traverse syntax tree node associated with production
					// for-iterator: statement-expression-list

						m_statement_expression_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_statement_expression_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule for-iterator
		//

		public void _init ()
		{
			m_statement_expression_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule for-iterator

		// counter of all nodes associated with syntax rule for-iterator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule for-iterator
		[DataMember (Name = "m_statement_expression_list")] public statement_expression_list m_statement_expression_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule for-iterator

		// delegate function (callback) prototype associated with syntax rule for-iterator
		public delegate bool for_iterator_Callback (SyntaxTreeCallbackReason reason, for_iterator.production_kind kind, for_iterator p_for_iterator);

		// event associated with syntax rule for-iterator
		public event for_iterator_Callback for_iterator_Event;

		// event trigger associated with syntax rule for-iterator
		public bool Raise_for_iterator_Event (SyntaxTreeCallbackReason reason, for_iterator.production_kind kind, for_iterator p_for_iterator)
		{
			bool? status = for_iterator_Event?.Invoke (reason, kind, p_for_iterator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule for-iterator
		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator
		//

		public void Traverse (for_iterator p_for_iterator)
		{
			if (p_for_iterator.isLocked())
				return;
			p_for_iterator.dolock();
			for_iterator.production_kind kind = (for_iterator.production_kind) p_for_iterator.kind;
			p_for_iterator.turn_reset ();
			if (Raise_for_iterator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_for_iterator))
			switch (kind)
			{
				case for_iterator.production_kind.g_for_iterator_1:
					// traverse syntax tree node associated with production
					// for-iterator: statement-expression-list

					if (Raise_for_iterator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_iterator))
						Traverse (p_for_iterator.m_statement_expression_list);
					p_for_iterator.turn_inc ();
					Raise_for_iterator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_iterator);
				break;
			}
			Raise_for_iterator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_for_iterator);
			p_for_iterator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator
		//

		public void TraverseCommon (for_iterator p_for_iterator)
		{
			for_iterator.production_kind kind = (for_iterator.production_kind) p_for_iterator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_for_iterator))
			switch (kind)
			{
				case for_iterator.production_kind.g_for_iterator_1:
					// traverse syntax tree node associated with production
					// for-iterator: statement-expression-list

						TraverseCommon (p_for_iterator.m_statement_expression_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_for_iterator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule for-iterator

		//
		// create syntax tree node associated with production
		// for-iterator: statement-expression-list

		//

		public for_iterator for_iterator_1 (statement_expression_list p_statement_expression_list)
		{
			for_iterator p_for_iterator_ref = new for_iterator(p_statement_expression_list);
			p_statement_expression_list.parent = p_for_iterator_ref;
			Raise_for_iterator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_iterator.production_kind.g_for_iterator_1, p_for_iterator_ref);
			return p_for_iterator_ref;
		}
		#endregion
	};
}
