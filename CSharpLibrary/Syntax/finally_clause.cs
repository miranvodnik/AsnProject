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
	// class associated with syntax rule finally-clause
	//

	[DataContract]
	public class	finally_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule finally-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule finally-clause
		{
			g_finally_clause_1 = 1,	// finally block

		};
		#endregion
		#region production markers associated with the syntax rule finally-clause

		// markers associated with production: finally-clause -> finally block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule finally-clause

		// Constructor declaration(s) associated with production(s) of syntax rule finally-clause

		//
		// Constructor associated with the following production(s)
		// finally-clause -> finally block

		//

		public finally_clause (SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._finally_clause_ID, (uint) production_kind.g_finally_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_finally = p_token;
			children[1] = m_block = p_block;
		}

		public finally_clause () { }

		// Copy constructor

		public finally_clause (finally_clause p_finally_clause) : base (p_finally_clause.id, p_finally_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_finally_clause.appInfo;
			switch ((production_kind) p_finally_clause.kind)
			{
				case production_kind.g_finally_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_finally = (p_finally_clause.m_finally != null) ? new SyntaxTreeToken (p_finally_clause.m_finally) : null) != null) m_finally.parent = this;
					if ((children [1] = m_block = (p_finally_clause.m_block != null) ? new block (p_finally_clause.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "finally_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new finally_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_finally?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule finally-clause

		// Content changing function(s) associated with production(s) of syntax rule finally-clause

		//
		// Content changing function associated with following production(s)
		// finally-clause -> finally block

		//

		public void change(SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_finally_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_finally = p_token;
			children [1] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule finally-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_finally != null) && m_finally.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule finally-clause

		//
		// emit production tree node associated with any production of syntax rule finally-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_finally_clause_1:
					// emit syntax tree node associated with production
					// finally-clause: finally block

					s += m_finally.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule finally-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "finally_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_finally_clause_1:
					// emit syntax tree node associated with production
					// finally-clause: finally block

					s += "finally";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule finally-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule finally-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			finally_clause.production_kind kind = (finally_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case finally_clause.production_kind.g_finally_clause_1:
					// traverse syntax tree node associated with production
					// finally-clause: finally block

						m_finally.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_finally?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule finally-clause
		//

		public void _init ()
		{
			m_finally = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule finally-clause

		// counter of all nodes associated with syntax rule finally-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule finally-clause
		[DataMember (Name = "m_finally")] public SyntaxTreeToken m_finally { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule finally-clause

		// delegate function (callback) prototype associated with syntax rule finally-clause
		public delegate bool finally_clause_Callback (SyntaxTreeCallbackReason reason, finally_clause.production_kind kind, finally_clause p_finally_clause);

		// event associated with syntax rule finally-clause
		public event finally_clause_Callback finally_clause_Event;

		// event trigger associated with syntax rule finally-clause
		public bool Raise_finally_clause_Event (SyntaxTreeCallbackReason reason, finally_clause.production_kind kind, finally_clause p_finally_clause)
		{
			bool? status = finally_clause_Event?.Invoke (reason, kind, p_finally_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule finally-clause
		//
		// traverse syntax tree node associated with any production of syntax rule finally-clause
		//

		public void Traverse (finally_clause p_finally_clause)
		{
			if (p_finally_clause.isLocked())
				return;
			p_finally_clause.dolock();
			finally_clause.production_kind kind = (finally_clause.production_kind) p_finally_clause.kind;
			p_finally_clause.turn_reset ();
			if (Raise_finally_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_finally_clause))
			switch (kind)
			{
				case finally_clause.production_kind.g_finally_clause_1:
					// traverse syntax tree node associated with production
					// finally-clause: finally block

					if (Raise_finally_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finally_clause))
						Traverse (p_finally_clause.m_block);
					p_finally_clause.turn_inc ();
					Raise_finally_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finally_clause);
				break;
			}
			Raise_finally_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_finally_clause);
			p_finally_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule finally-clause
		//

		public void TraverseCommon (finally_clause p_finally_clause)
		{
			finally_clause.production_kind kind = (finally_clause.production_kind) p_finally_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_finally_clause))
			switch (kind)
			{
				case finally_clause.production_kind.g_finally_clause_1:
					// traverse syntax tree node associated with production
					// finally-clause: finally block

						TraverseCommon (p_finally_clause.m_finally);
						TraverseCommon (p_finally_clause.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_finally_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule finally-clause

		//
		// create syntax tree node associated with production
		// finally-clause: finally block

		//

		public finally_clause finally_clause_1 (SyntaxTreeToken p_token, block p_block)
		{
			finally_clause p_finally_clause_ref = new finally_clause(p_token, p_block);
			p_token.parent = p_finally_clause_ref;
			p_block.parent = p_finally_clause_ref;
			Raise_finally_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, finally_clause.production_kind.g_finally_clause_1, p_finally_clause_ref);
			return p_finally_clause_ref;
		}
		#endregion
	};
}
