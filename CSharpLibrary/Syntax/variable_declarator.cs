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
	// class associated with syntax rule variable-declarator
	//

	[DataContract]
	public class	variable_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-declarator
		{
			g_variable_declarator_1 = 1,	// identifier

			g_variable_declarator_2 = 2,	// identifier '=' variable-initializer

		};
		#endregion
		#region production markers associated with the syntax rule variable-declarator

		// markers associated with production: variable-declarator -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: variable-declarator -> identifier '=' variable-initializer

		public enum production_marker_2 : ushort
		{
			m_identifier,
			m_variable_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule variable-declarator

		//
		// Constructor associated with the following production(s)
		// variable-declarator -> identifier

		//

		public variable_declarator (identifier p_identifier) : base ((uint) ProductionID._variable_declarator_ID, (uint) production_kind.g_variable_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// variable-declarator -> identifier '=' variable-initializer

		//

		public variable_declarator (identifier p_identifier, SyntaxTreeToken p_token, variable_initializer p_variable_initializer) : base ((uint) ProductionID._variable_declarator_ID, (uint) production_kind.g_variable_declarator_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_equ_op = p_token;
			children[2] = m_variable_initializer = p_variable_initializer;
		}

		public variable_declarator () { }

		// Copy constructor

		public variable_declarator (variable_declarator p_variable_declarator) : base (p_variable_declarator.id, p_variable_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_declarator.appInfo;
			switch ((production_kind) p_variable_declarator.kind)
			{
				case production_kind.g_variable_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_variable_declarator.m_identifier != null) ? new identifier (p_variable_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_variable_declarator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_variable_declarator.m_identifier != null) ? new identifier (p_variable_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_equ_op = (p_variable_declarator.m_equ_op != null) ? new SyntaxTreeToken (p_variable_declarator.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_variable_initializer = (p_variable_declarator.m_variable_initializer != null) ? new variable_initializer (p_variable_declarator.m_variable_initializer) : null) != null) m_variable_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_variable_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-declarator

		// Content changing function(s) associated with production(s) of syntax rule variable-declarator

		//
		// Content changing function associated with following production(s)
		// variable-declarator -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variable-declarator -> identifier '=' variable-initializer

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, variable_initializer p_variable_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_declarator_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_equ_op = p_token;
			children [2] = m_variable_initializer = p_variable_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_variable_initializer != null) && m_variable_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-declarator

		//
		// emit production tree node associated with any production of syntax rule variable-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variable_declarator_1:
					// emit syntax tree node associated with production
					// variable-declarator: identifier

					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_variable_declarator_2:
					// emit syntax tree node associated with production
					// variable-declarator: identifier '=' variable-initializer

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_variable_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variable_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variable_declarator_1:
					// emit syntax tree node associated with production
					// variable-declarator: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_variable_declarator_2:
					// emit syntax tree node associated with production
					// variable-declarator: identifier '=' variable-initializer

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_variable_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variable_declarator.production_kind kind = (variable_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variable_declarator.production_kind.g_variable_declarator_1:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier

						m_identifier.Visit (visitor, appData);
				break;
				case variable_declarator.production_kind.g_variable_declarator_2:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier '=' variable-initializer

						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_variable_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_equ_op?.reparent (this);
			m_variable_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variable-declarator
		//

		public void _init ()
		{
			m_identifier = null;
			m_equ_op = null;
			m_variable_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-declarator

		// counter of all nodes associated with syntax rule variable-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-declarator
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_variable_initializer")] public variable_initializer m_variable_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-declarator

		// delegate function (callback) prototype associated with syntax rule variable-declarator
		public delegate bool variable_declarator_Callback (SyntaxTreeCallbackReason reason, variable_declarator.production_kind kind, variable_declarator p_variable_declarator);

		// event associated with syntax rule variable-declarator
		public event variable_declarator_Callback variable_declarator_Event;

		// event trigger associated with syntax rule variable-declarator
		public bool Raise_variable_declarator_Event (SyntaxTreeCallbackReason reason, variable_declarator.production_kind kind, variable_declarator p_variable_declarator)
		{
			bool? status = variable_declarator_Event?.Invoke (reason, kind, p_variable_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarator
		//

		public void Traverse (variable_declarator p_variable_declarator)
		{
			if (p_variable_declarator.isLocked())
				return;
			p_variable_declarator.dolock();
			variable_declarator.production_kind kind = (variable_declarator.production_kind) p_variable_declarator.kind;
			p_variable_declarator.turn_reset ();
			if (Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variable_declarator))
			switch (kind)
			{
				case variable_declarator.production_kind.g_variable_declarator_1:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier

					if (Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_declarator))
						Traverse (p_variable_declarator.m_identifier);
					p_variable_declarator.turn_inc ();
					Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_declarator);
				break;
				case variable_declarator.production_kind.g_variable_declarator_2:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier '=' variable-initializer

					if (Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_declarator))
						Traverse (p_variable_declarator.m_identifier);
					p_variable_declarator.turn_inc ();
					if (Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_declarator))
						Traverse (p_variable_declarator.m_variable_initializer);
					p_variable_declarator.turn_inc ();
					Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_declarator);
				break;
			}
			Raise_variable_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variable_declarator);
			p_variable_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-declarator
		//

		public void TraverseCommon (variable_declarator p_variable_declarator)
		{
			variable_declarator.production_kind kind = (variable_declarator.production_kind) p_variable_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variable_declarator))
			switch (kind)
			{
				case variable_declarator.production_kind.g_variable_declarator_1:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier

						TraverseCommon (p_variable_declarator.m_identifier);
				break;
				case variable_declarator.production_kind.g_variable_declarator_2:
					// traverse syntax tree node associated with production
					// variable-declarator: identifier '=' variable-initializer

						TraverseCommon (p_variable_declarator.m_identifier);
						TraverseCommon (p_variable_declarator.m_equ_op);
						TraverseCommon (p_variable_declarator.m_variable_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variable_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-declarator

		//
		// create syntax tree node associated with production
		// variable-declarator: identifier

		//

		public variable_declarator variable_declarator_1 (identifier p_identifier)
		{
			variable_declarator p_variable_declarator_ref = new variable_declarator(p_identifier);
			p_identifier.parent = p_variable_declarator_ref;
			Raise_variable_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_declarator.production_kind.g_variable_declarator_1, p_variable_declarator_ref);
			return p_variable_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// variable-declarator: identifier '=' variable-initializer

		//

		public variable_declarator variable_declarator_2 (identifier p_identifier, SyntaxTreeToken p_token, variable_initializer p_variable_initializer)
		{
			variable_declarator p_variable_declarator_ref = new variable_declarator(p_identifier, p_token, p_variable_initializer);
			p_identifier.parent = p_variable_declarator_ref;
			p_token.parent = p_variable_declarator_ref;
			p_variable_initializer.parent = p_variable_declarator_ref;
			Raise_variable_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_declarator.production_kind.g_variable_declarator_2, p_variable_declarator_ref);
			return p_variable_declarator_ref;
		}
		#endregion
	};
}
