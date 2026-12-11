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
	// class associated with syntax rule operator-declarator
	//

	[DataContract]
	public class	operator_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule operator-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule operator-declarator
		{
			g_operator_declarator_1 = 1,	// unary-operator-declarator

			g_operator_declarator_2 = 2,	// binary-operator-declarator

			g_operator_declarator_3 = 3,	// conversion-operator-declarator

		};
		#endregion
		#region production markers associated with the syntax rule operator-declarator

		// markers associated with production: operator-declarator -> unary-operator-declarator

		public enum production_marker_1 : ushort
		{
			m_unary_operator_declarator,
			final
		};

		// markers associated with production: operator-declarator -> binary-operator-declarator

		public enum production_marker_2 : ushort
		{
			m_binary_operator_declarator,
			final
		};

		// markers associated with production: operator-declarator -> conversion-operator-declarator

		public enum production_marker_3 : ushort
		{
			m_conversion_operator_declarator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule operator-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule operator-declarator

		//
		// Constructor associated with the following production(s)
		// operator-declarator -> unary-operator-declarator

		//

		public operator_declarator (unary_operator_declarator p_unary_operator_declarator) : base ((uint) ProductionID._operator_declarator_ID, (uint) production_kind.g_operator_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unary_operator_declarator = p_unary_operator_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// operator-declarator -> binary-operator-declarator

		//

		public operator_declarator (binary_operator_declarator p_binary_operator_declarator) : base ((uint) ProductionID._operator_declarator_ID, (uint) production_kind.g_operator_declarator_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_binary_operator_declarator = p_binary_operator_declarator;
		}

		//
		// Constructor associated with the following production(s)
		// operator-declarator -> conversion-operator-declarator

		//

		public operator_declarator (conversion_operator_declarator p_conversion_operator_declarator) : base ((uint) ProductionID._operator_declarator_ID, (uint) production_kind.g_operator_declarator_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_conversion_operator_declarator = p_conversion_operator_declarator;
		}

		public operator_declarator () { }

		// Copy constructor

		public operator_declarator (operator_declarator p_operator_declarator) : base (p_operator_declarator.id, p_operator_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_operator_declarator.appInfo;
			switch ((production_kind) p_operator_declarator.kind)
			{
				case production_kind.g_operator_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unary_operator_declarator = (p_operator_declarator.m_unary_operator_declarator != null) ? new unary_operator_declarator (p_operator_declarator.m_unary_operator_declarator) : null) != null) m_unary_operator_declarator.parent = this;
					break;
				case production_kind.g_operator_declarator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_binary_operator_declarator = (p_operator_declarator.m_binary_operator_declarator != null) ? new binary_operator_declarator (p_operator_declarator.m_binary_operator_declarator) : null) != null) m_binary_operator_declarator.parent = this;
					break;
				case production_kind.g_operator_declarator_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_conversion_operator_declarator = (p_operator_declarator.m_conversion_operator_declarator != null) ? new conversion_operator_declarator (p_operator_declarator.m_conversion_operator_declarator) : null) != null) m_conversion_operator_declarator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "operator_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new operator_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unary_operator_declarator?.Dispose ();
			m_binary_operator_declarator?.Dispose ();
			m_conversion_operator_declarator?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule operator-declarator

		// Content changing function(s) associated with production(s) of syntax rule operator-declarator

		//
		// Content changing function associated with following production(s)
		// operator-declarator -> unary-operator-declarator

		//

		public void change(unary_operator_declarator p_unary_operator_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unary_operator_declarator = p_unary_operator_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-declarator -> binary-operator-declarator

		//

		public void change(binary_operator_declarator p_binary_operator_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_declarator_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_binary_operator_declarator = p_binary_operator_declarator;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-declarator -> conversion-operator-declarator

		//

		public void change(conversion_operator_declarator p_conversion_operator_declarator)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_declarator_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_conversion_operator_declarator = p_conversion_operator_declarator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule operator-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unary_operator_declarator != null) && m_unary_operator_declarator.checkInclusion (element) ||
				(m_binary_operator_declarator != null) && m_binary_operator_declarator.checkInclusion (element) ||
				(m_conversion_operator_declarator != null) && m_conversion_operator_declarator.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule operator-declarator

		//
		// emit production tree node associated with any production of syntax rule operator-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_operator_declarator_1:
					// emit syntax tree node associated with production
					// operator-declarator: unary-operator-declarator

					s += m_unary_operator_declarator.Emit (depth - 1);
				break;
				case production_kind.g_operator_declarator_2:
					// emit syntax tree node associated with production
					// operator-declarator: binary-operator-declarator

					s += m_binary_operator_declarator.Emit (depth - 1);
				break;
				case production_kind.g_operator_declarator_3:
					// emit syntax tree node associated with production
					// operator-declarator: conversion-operator-declarator

					s += m_conversion_operator_declarator.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule operator-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "operator_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_operator_declarator_1:
					// emit syntax tree node associated with production
					// operator-declarator: unary-operator-declarator

					s += m_unary_operator_declarator.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_operator_declarator_2:
					// emit syntax tree node associated with production
					// operator-declarator: binary-operator-declarator

					s += m_binary_operator_declarator.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_operator_declarator_3:
					// emit syntax tree node associated with production
					// operator-declarator: conversion-operator-declarator

					s += m_conversion_operator_declarator.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule operator-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule operator-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			operator_declarator.production_kind kind = (operator_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case operator_declarator.production_kind.g_operator_declarator_1:
					// traverse syntax tree node associated with production
					// operator-declarator: unary-operator-declarator

						m_unary_operator_declarator.Visit (visitor, appData);
				break;
				case operator_declarator.production_kind.g_operator_declarator_2:
					// traverse syntax tree node associated with production
					// operator-declarator: binary-operator-declarator

						m_binary_operator_declarator.Visit (visitor, appData);
				break;
				case operator_declarator.production_kind.g_operator_declarator_3:
					// traverse syntax tree node associated with production
					// operator-declarator: conversion-operator-declarator

						m_conversion_operator_declarator.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unary_operator_declarator?.reparent (this);
			m_binary_operator_declarator?.reparent (this);
			m_conversion_operator_declarator?.reparent (this);
		}

		//
		// initialize object associated with syntax rule operator-declarator
		//

		public void _init ()
		{
			m_unary_operator_declarator = null;
			m_binary_operator_declarator = null;
			m_conversion_operator_declarator = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule operator-declarator

		// counter of all nodes associated with syntax rule operator-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule operator-declarator
		[DataMember (Name = "m_unary_operator_declarator")] public unary_operator_declarator m_unary_operator_declarator { get; private set; }
		[DataMember (Name = "m_binary_operator_declarator")] public binary_operator_declarator m_binary_operator_declarator { get; private set; }
		[DataMember (Name = "m_conversion_operator_declarator")] public conversion_operator_declarator m_conversion_operator_declarator { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule operator-declarator

		// delegate function (callback) prototype associated with syntax rule operator-declarator
		public delegate bool operator_declarator_Callback (SyntaxTreeCallbackReason reason, operator_declarator.production_kind kind, operator_declarator p_operator_declarator);

		// event associated with syntax rule operator-declarator
		public event operator_declarator_Callback operator_declarator_Event;

		// event trigger associated with syntax rule operator-declarator
		public bool Raise_operator_declarator_Event (SyntaxTreeCallbackReason reason, operator_declarator.production_kind kind, operator_declarator p_operator_declarator)
		{
			bool? status = operator_declarator_Event?.Invoke (reason, kind, p_operator_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule operator-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule operator-declarator
		//

		public void Traverse (operator_declarator p_operator_declarator)
		{
			if (p_operator_declarator.isLocked())
				return;
			p_operator_declarator.dolock();
			operator_declarator.production_kind kind = (operator_declarator.production_kind) p_operator_declarator.kind;
			p_operator_declarator.turn_reset ();
			if (Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_operator_declarator))
			switch (kind)
			{
				case operator_declarator.production_kind.g_operator_declarator_1:
					// traverse syntax tree node associated with production
					// operator-declarator: unary-operator-declarator

					if (Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator))
						Traverse (p_operator_declarator.m_unary_operator_declarator);
					p_operator_declarator.turn_inc ();
					Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator);
				break;
				case operator_declarator.production_kind.g_operator_declarator_2:
					// traverse syntax tree node associated with production
					// operator-declarator: binary-operator-declarator

					if (Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator))
						Traverse (p_operator_declarator.m_binary_operator_declarator);
					p_operator_declarator.turn_inc ();
					Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator);
				break;
				case operator_declarator.production_kind.g_operator_declarator_3:
					// traverse syntax tree node associated with production
					// operator-declarator: conversion-operator-declarator

					if (Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator))
						Traverse (p_operator_declarator.m_conversion_operator_declarator);
					p_operator_declarator.turn_inc ();
					Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declarator);
				break;
			}
			Raise_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_operator_declarator);
			p_operator_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule operator-declarator
		//

		public void TraverseCommon (operator_declarator p_operator_declarator)
		{
			operator_declarator.production_kind kind = (operator_declarator.production_kind) p_operator_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_operator_declarator))
			switch (kind)
			{
				case operator_declarator.production_kind.g_operator_declarator_1:
					// traverse syntax tree node associated with production
					// operator-declarator: unary-operator-declarator

						TraverseCommon (p_operator_declarator.m_unary_operator_declarator);
				break;
				case operator_declarator.production_kind.g_operator_declarator_2:
					// traverse syntax tree node associated with production
					// operator-declarator: binary-operator-declarator

						TraverseCommon (p_operator_declarator.m_binary_operator_declarator);
				break;
				case operator_declarator.production_kind.g_operator_declarator_3:
					// traverse syntax tree node associated with production
					// operator-declarator: conversion-operator-declarator

						TraverseCommon (p_operator_declarator.m_conversion_operator_declarator);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_operator_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule operator-declarator

		//
		// create syntax tree node associated with production
		// operator-declarator: unary-operator-declarator

		//

		public operator_declarator operator_declarator_1 (unary_operator_declarator p_unary_operator_declarator)
		{
			operator_declarator p_operator_declarator_ref = new operator_declarator(p_unary_operator_declarator);
			p_unary_operator_declarator.parent = p_operator_declarator_ref;
			Raise_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_declarator.production_kind.g_operator_declarator_1, p_operator_declarator_ref);
			return p_operator_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-declarator: binary-operator-declarator

		//

		public operator_declarator operator_declarator_2 (binary_operator_declarator p_binary_operator_declarator)
		{
			operator_declarator p_operator_declarator_ref = new operator_declarator(p_binary_operator_declarator);
			p_binary_operator_declarator.parent = p_operator_declarator_ref;
			Raise_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_declarator.production_kind.g_operator_declarator_2, p_operator_declarator_ref);
			return p_operator_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-declarator: conversion-operator-declarator

		//

		public operator_declarator operator_declarator_3 (conversion_operator_declarator p_conversion_operator_declarator)
		{
			operator_declarator p_operator_declarator_ref = new operator_declarator(p_conversion_operator_declarator);
			p_conversion_operator_declarator.parent = p_operator_declarator_ref;
			Raise_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_declarator.production_kind.g_operator_declarator_3, p_operator_declarator_ref);
			return p_operator_declarator_ref;
		}
		#endregion
	};
}
