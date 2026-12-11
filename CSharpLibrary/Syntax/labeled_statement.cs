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
	// class associated with syntax rule labeled-statement
	//

	[DataContract]
	public class	labeled_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule labeled-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule labeled-statement
		{
			g_labeled_statement_1 = 1,	// identifier ':' statement

		};
		#endregion
		#region production markers associated with the syntax rule labeled-statement

		// markers associated with production: labeled-statement -> identifier ':' statement

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule labeled-statement

		// Constructor declaration(s) associated with production(s) of syntax rule labeled-statement

		//
		// Constructor associated with the following production(s)
		// labeled-statement -> identifier ':' statement

		//

		public labeled_statement (identifier p_identifier, SyntaxTreeToken p_token, statement p_statement) : base ((uint) ProductionID._labeled_statement_ID, (uint) production_kind.g_labeled_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_colon = p_token;
			children[2] = m_statement = p_statement;
		}

		public labeled_statement () { }

		// Copy constructor

		public labeled_statement (labeled_statement p_labeled_statement) : base (p_labeled_statement.id, p_labeled_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_labeled_statement.appInfo;
			switch ((production_kind) p_labeled_statement.kind)
			{
				case production_kind.g_labeled_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_labeled_statement.m_identifier != null) ? new identifier (p_labeled_statement.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_colon = (p_labeled_statement.m_colon != null) ? new SyntaxTreeToken (p_labeled_statement.m_colon) : null) != null) m_colon.parent = this;
					if ((children [2] = m_statement = (p_labeled_statement.m_statement != null) ? new statement (p_labeled_statement.m_statement) : null) != null) m_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "labeled_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new labeled_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_colon?.Dispose ();
			m_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule labeled-statement

		// Content changing function(s) associated with production(s) of syntax rule labeled-statement

		//
		// Content changing function associated with following production(s)
		// labeled-statement -> identifier ':' statement

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, statement p_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_labeled_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_colon = p_token;
			children [2] = m_statement = p_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule labeled-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_statement != null) && m_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule labeled-statement

		//
		// emit production tree node associated with any production of syntax rule labeled-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_labeled_statement_1:
					// emit syntax tree node associated with production
					// labeled-statement: identifier ':' statement

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule labeled-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "labeled_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_labeled_statement_1:
					// emit syntax tree node associated with production
					// labeled-statement: identifier ':' statement

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
					s += ' ';
					s += m_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule labeled-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule labeled-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			labeled_statement.production_kind kind = (labeled_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case labeled_statement.production_kind.g_labeled_statement_1:
					// traverse syntax tree node associated with production
					// labeled-statement: identifier ':' statement

						m_identifier.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
						m_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_colon?.reparent (this);
			m_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule labeled-statement
		//

		public void _init ()
		{
			m_identifier = null;
			m_colon = null;
			m_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule labeled-statement

		// counter of all nodes associated with syntax rule labeled-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule labeled-statement
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_statement")] public statement m_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule labeled-statement

		// delegate function (callback) prototype associated with syntax rule labeled-statement
		public delegate bool labeled_statement_Callback (SyntaxTreeCallbackReason reason, labeled_statement.production_kind kind, labeled_statement p_labeled_statement);

		// event associated with syntax rule labeled-statement
		public event labeled_statement_Callback labeled_statement_Event;

		// event trigger associated with syntax rule labeled-statement
		public bool Raise_labeled_statement_Event (SyntaxTreeCallbackReason reason, labeled_statement.production_kind kind, labeled_statement p_labeled_statement)
		{
			bool? status = labeled_statement_Event?.Invoke (reason, kind, p_labeled_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule labeled-statement
		//
		// traverse syntax tree node associated with any production of syntax rule labeled-statement
		//

		public void Traverse (labeled_statement p_labeled_statement)
		{
			if (p_labeled_statement.isLocked())
				return;
			p_labeled_statement.dolock();
			labeled_statement.production_kind kind = (labeled_statement.production_kind) p_labeled_statement.kind;
			p_labeled_statement.turn_reset ();
			if (Raise_labeled_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_labeled_statement))
			switch (kind)
			{
				case labeled_statement.production_kind.g_labeled_statement_1:
					// traverse syntax tree node associated with production
					// labeled-statement: identifier ':' statement

					if (Raise_labeled_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_labeled_statement))
						Traverse (p_labeled_statement.m_identifier);
					p_labeled_statement.turn_inc ();
					if (Raise_labeled_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_labeled_statement))
						Traverse (p_labeled_statement.m_statement);
					p_labeled_statement.turn_inc ();
					Raise_labeled_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_labeled_statement);
				break;
			}
			Raise_labeled_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_labeled_statement);
			p_labeled_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule labeled-statement
		//

		public void TraverseCommon (labeled_statement p_labeled_statement)
		{
			labeled_statement.production_kind kind = (labeled_statement.production_kind) p_labeled_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_labeled_statement))
			switch (kind)
			{
				case labeled_statement.production_kind.g_labeled_statement_1:
					// traverse syntax tree node associated with production
					// labeled-statement: identifier ':' statement

						TraverseCommon (p_labeled_statement.m_identifier);
						TraverseCommon (p_labeled_statement.m_colon);
						TraverseCommon (p_labeled_statement.m_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_labeled_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule labeled-statement

		//
		// create syntax tree node associated with production
		// labeled-statement: identifier ':' statement

		//

		public labeled_statement labeled_statement_1 (identifier p_identifier, SyntaxTreeToken p_token, statement p_statement)
		{
			labeled_statement p_labeled_statement_ref = new labeled_statement(p_identifier, p_token, p_statement);
			p_identifier.parent = p_labeled_statement_ref;
			p_token.parent = p_labeled_statement_ref;
			p_statement.parent = p_labeled_statement_ref;
			Raise_labeled_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, labeled_statement.production_kind.g_labeled_statement_1, p_labeled_statement_ref);
			return p_labeled_statement_ref;
		}
		#endregion
	};
}
