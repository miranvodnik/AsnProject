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
	// class associated with syntax rule unsafe-statement
	//

	[DataContract]
	public class	unsafe_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unsafe-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unsafe-statement
		{
			g_unsafe_statement_1 = 1,	// unsafe block

		};
		#endregion
		#region production markers associated with the syntax rule unsafe-statement

		// markers associated with production: unsafe-statement -> unsafe block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unsafe-statement

		// Constructor declaration(s) associated with production(s) of syntax rule unsafe-statement

		//
		// Constructor associated with the following production(s)
		// unsafe-statement -> unsafe block

		//

		public unsafe_statement (SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._unsafe_statement_ID, (uint) production_kind.g_unsafe_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_unsafe = p_token;
			children[1] = m_block = p_block;
		}

		public unsafe_statement () { }

		// Copy constructor

		public unsafe_statement (unsafe_statement p_unsafe_statement) : base (p_unsafe_statement.id, p_unsafe_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unsafe_statement.appInfo;
			switch ((production_kind) p_unsafe_statement.kind)
			{
				case production_kind.g_unsafe_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_unsafe = (p_unsafe_statement.m_unsafe != null) ? new SyntaxTreeToken (p_unsafe_statement.m_unsafe) : null) != null) m_unsafe.parent = this;
					if ((children [1] = m_block = (p_unsafe_statement.m_block != null) ? new block (p_unsafe_statement.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unsafe_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unsafe_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unsafe?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unsafe-statement

		// Content changing function(s) associated with production(s) of syntax rule unsafe-statement

		//
		// Content changing function associated with following production(s)
		// unsafe-statement -> unsafe block

		//

		public void change(SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_unsafe_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_unsafe = p_token;
			children [1] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unsafe-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unsafe != null) && m_unsafe.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unsafe-statement

		//
		// emit production tree node associated with any production of syntax rule unsafe-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unsafe_statement_1:
					// emit syntax tree node associated with production
					// unsafe-statement: unsafe block

					s += m_unsafe.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unsafe-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unsafe_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unsafe_statement_1:
					// emit syntax tree node associated with production
					// unsafe-statement: unsafe block

					s += "unsafe";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unsafe-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unsafe_statement.production_kind kind = (unsafe_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unsafe_statement.production_kind.g_unsafe_statement_1:
					// traverse syntax tree node associated with production
					// unsafe-statement: unsafe block

						m_unsafe.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unsafe?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unsafe-statement
		//

		public void _init ()
		{
			m_unsafe = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unsafe-statement

		// counter of all nodes associated with syntax rule unsafe-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unsafe-statement
		[DataMember (Name = "m_unsafe")] public SyntaxTreeToken m_unsafe { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unsafe-statement

		// delegate function (callback) prototype associated with syntax rule unsafe-statement
		public delegate bool unsafe_statement_Callback (SyntaxTreeCallbackReason reason, unsafe_statement.production_kind kind, unsafe_statement p_unsafe_statement);

		// event associated with syntax rule unsafe-statement
		public event unsafe_statement_Callback unsafe_statement_Event;

		// event trigger associated with syntax rule unsafe-statement
		public bool Raise_unsafe_statement_Event (SyntaxTreeCallbackReason reason, unsafe_statement.production_kind kind, unsafe_statement p_unsafe_statement)
		{
			bool? status = unsafe_statement_Event?.Invoke (reason, kind, p_unsafe_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unsafe-statement
		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-statement
		//

		public void Traverse (unsafe_statement p_unsafe_statement)
		{
			if (p_unsafe_statement.isLocked())
				return;
			p_unsafe_statement.dolock();
			unsafe_statement.production_kind kind = (unsafe_statement.production_kind) p_unsafe_statement.kind;
			p_unsafe_statement.turn_reset ();
			if (Raise_unsafe_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unsafe_statement))
			switch (kind)
			{
				case unsafe_statement.production_kind.g_unsafe_statement_1:
					// traverse syntax tree node associated with production
					// unsafe-statement: unsafe block

					if (Raise_unsafe_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unsafe_statement))
						Traverse (p_unsafe_statement.m_block);
					p_unsafe_statement.turn_inc ();
					Raise_unsafe_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unsafe_statement);
				break;
			}
			Raise_unsafe_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unsafe_statement);
			p_unsafe_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-statement
		//

		public void TraverseCommon (unsafe_statement p_unsafe_statement)
		{
			unsafe_statement.production_kind kind = (unsafe_statement.production_kind) p_unsafe_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unsafe_statement))
			switch (kind)
			{
				case unsafe_statement.production_kind.g_unsafe_statement_1:
					// traverse syntax tree node associated with production
					// unsafe-statement: unsafe block

						TraverseCommon (p_unsafe_statement.m_unsafe);
						TraverseCommon (p_unsafe_statement.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unsafe_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unsafe-statement

		//
		// create syntax tree node associated with production
		// unsafe-statement: unsafe block

		//

		public unsafe_statement unsafe_statement_1 (SyntaxTreeToken p_token, block p_block)
		{
			unsafe_statement p_unsafe_statement_ref = new unsafe_statement(p_token, p_block);
			p_token.parent = p_unsafe_statement_ref;
			p_block.parent = p_unsafe_statement_ref;
			Raise_unsafe_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unsafe_statement.production_kind.g_unsafe_statement_1, p_unsafe_statement_ref);
			return p_unsafe_statement_ref;
		}
		#endregion
	};
}
