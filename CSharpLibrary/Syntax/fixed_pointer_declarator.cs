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
	// class associated with syntax rule fixed-pointer-declarator
	//

	[DataContract]
	public class	fixed_pointer_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-pointer-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-pointer-declarator
		{
			g_fixed_pointer_declarator_1 = 1,	// identifier '=' fixed-pointer-initializer

		};
		#endregion
		#region production markers associated with the syntax rule fixed-pointer-declarator

		// markers associated with production: fixed-pointer-declarator -> identifier '=' fixed-pointer-initializer

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_fixed_pointer_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-pointer-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-pointer-declarator

		//
		// Constructor associated with the following production(s)
		// fixed-pointer-declarator -> identifier '=' fixed-pointer-initializer

		//

		public fixed_pointer_declarator (identifier p_identifier, SyntaxTreeToken p_token, fixed_pointer_initializer p_fixed_pointer_initializer) : base ((uint) ProductionID._fixed_pointer_declarator_ID, (uint) production_kind.g_fixed_pointer_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_equ_op = p_token;
			children[2] = m_fixed_pointer_initializer = p_fixed_pointer_initializer;
		}

		public fixed_pointer_declarator () { }

		// Copy constructor

		public fixed_pointer_declarator (fixed_pointer_declarator p_fixed_pointer_declarator) : base (p_fixed_pointer_declarator.id, p_fixed_pointer_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_pointer_declarator.appInfo;
			switch ((production_kind) p_fixed_pointer_declarator.kind)
			{
				case production_kind.g_fixed_pointer_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_fixed_pointer_declarator.m_identifier != null) ? new identifier (p_fixed_pointer_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_equ_op = (p_fixed_pointer_declarator.m_equ_op != null) ? new SyntaxTreeToken (p_fixed_pointer_declarator.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_fixed_pointer_initializer = (p_fixed_pointer_declarator.m_fixed_pointer_initializer != null) ? new fixed_pointer_initializer (p_fixed_pointer_declarator.m_fixed_pointer_initializer) : null) != null) m_fixed_pointer_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_pointer_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_pointer_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_fixed_pointer_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-pointer-declarator

		// Content changing function(s) associated with production(s) of syntax rule fixed-pointer-declarator

		//
		// Content changing function associated with following production(s)
		// fixed-pointer-declarator -> identifier '=' fixed-pointer-initializer

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, fixed_pointer_initializer p_fixed_pointer_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_pointer_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_equ_op = p_token;
			children [2] = m_fixed_pointer_initializer = p_fixed_pointer_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-pointer-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_fixed_pointer_initializer != null) && m_fixed_pointer_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-pointer-declarator

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_pointer_declarator_1:
					// emit syntax tree node associated with production
					// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_fixed_pointer_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-pointer-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_pointer_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_pointer_declarator_1:
					// emit syntax tree node associated with production
					// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_fixed_pointer_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-pointer-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_pointer_declarator.production_kind kind = (fixed_pointer_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_pointer_declarator.production_kind.g_fixed_pointer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_fixed_pointer_initializer.Visit (visitor, appData);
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
			m_fixed_pointer_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-pointer-declarator
		//

		public void _init ()
		{
			m_identifier = null;
			m_equ_op = null;
			m_fixed_pointer_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-pointer-declarator

		// counter of all nodes associated with syntax rule fixed-pointer-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-pointer-declarator
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_fixed_pointer_initializer")] public fixed_pointer_initializer m_fixed_pointer_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-pointer-declarator

		// delegate function (callback) prototype associated with syntax rule fixed-pointer-declarator
		public delegate bool fixed_pointer_declarator_Callback (SyntaxTreeCallbackReason reason, fixed_pointer_declarator.production_kind kind, fixed_pointer_declarator p_fixed_pointer_declarator);

		// event associated with syntax rule fixed-pointer-declarator
		public event fixed_pointer_declarator_Callback fixed_pointer_declarator_Event;

		// event trigger associated with syntax rule fixed-pointer-declarator
		public bool Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason reason, fixed_pointer_declarator.production_kind kind, fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			bool? status = fixed_pointer_declarator_Event?.Invoke (reason, kind, p_fixed_pointer_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-pointer-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarator
		//

		public void Traverse (fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			if (p_fixed_pointer_declarator.isLocked())
				return;
			p_fixed_pointer_declarator.dolock();
			fixed_pointer_declarator.production_kind kind = (fixed_pointer_declarator.production_kind) p_fixed_pointer_declarator.kind;
			p_fixed_pointer_declarator.turn_reset ();
			if (Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_pointer_declarator))
			switch (kind)
			{
				case fixed_pointer_declarator.production_kind.g_fixed_pointer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

					if (Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_declarator))
						Traverse (p_fixed_pointer_declarator.m_identifier);
					p_fixed_pointer_declarator.turn_inc ();
					if (Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_declarator))
						Traverse (p_fixed_pointer_declarator.m_fixed_pointer_initializer);
					p_fixed_pointer_declarator.turn_inc ();
					Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_pointer_declarator);
				break;
			}
			Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_pointer_declarator);
			p_fixed_pointer_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-pointer-declarator
		//

		public void TraverseCommon (fixed_pointer_declarator p_fixed_pointer_declarator)
		{
			fixed_pointer_declarator.production_kind kind = (fixed_pointer_declarator.production_kind) p_fixed_pointer_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_pointer_declarator))
			switch (kind)
			{
				case fixed_pointer_declarator.production_kind.g_fixed_pointer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

						TraverseCommon (p_fixed_pointer_declarator.m_identifier);
						TraverseCommon (p_fixed_pointer_declarator.m_equ_op);
						TraverseCommon (p_fixed_pointer_declarator.m_fixed_pointer_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_pointer_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-pointer-declarator

		//
		// create syntax tree node associated with production
		// fixed-pointer-declarator: identifier '=' fixed-pointer-initializer

		//

		public fixed_pointer_declarator fixed_pointer_declarator_1 (identifier p_identifier, SyntaxTreeToken p_token, fixed_pointer_initializer p_fixed_pointer_initializer)
		{
			fixed_pointer_declarator p_fixed_pointer_declarator_ref = new fixed_pointer_declarator(p_identifier, p_token, p_fixed_pointer_initializer);
			p_identifier.parent = p_fixed_pointer_declarator_ref;
			p_token.parent = p_fixed_pointer_declarator_ref;
			p_fixed_pointer_initializer.parent = p_fixed_pointer_declarator_ref;
			Raise_fixed_pointer_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_pointer_declarator.production_kind.g_fixed_pointer_declarator_1, p_fixed_pointer_declarator_ref);
			return p_fixed_pointer_declarator_ref;
		}
		#endregion
	};
}
